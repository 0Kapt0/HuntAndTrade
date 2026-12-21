using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public enum AnimalState
{
    Idle,
    Alert,
    Moving,
    Stopped,
    Down
}

public class AnimalBase : MonoBehaviour
{
    public AnimalState currentState = AnimalState.Idle;
    public AnimalData animalData;
    [HideInInspector] public Transform player;

    [SerializeField] private Animator animator;
    [SerializeField] private float turnSharpness = 8f;   // higher = snappier, lower = heavier
    [SerializeField] private float deathPush = 2f;       // strength of the shove when the animal dies
    [SerializeField] private float roamAfterFleeDelay = 2f; 

    protected float alertTimer;
    protected float reactionDelay;
    protected Vector3 moveStartPosition;
    protected Vector3 fleeDirection;

    private Vector3 lastPosition;

    private Vector3 spawnPosition;
    private Vector3 roamTarget;
    private bool hasRoamTarget;
    private float roamPauseTimer;

    private float stoppedTimer;        
    private bool roamingAfterFlee;     
    private bool isPanicking;          
    private float nextPanicPathTime;   

    private Vector3 originalScale;
    private Renderer[] renderers;
    private Rigidbody[] ragdollBodies;

    private float nextPlayerSearchTime;
    private GameObject playerObject;
    private IPlayerInfo playerInfo;

    private NavMeshAgent agent;

    [Header("Sounds")]
    private AudioSource sourceCry;
    private AudioSource sourceDie;
    private AudioSource sourceWalk;
    public SoundData walkingSoundData;
    public SoundData crySoundData;
    public SoundData dyingSoundData;
    public float stepDistance = 0.1f; // pour la distance entre les sons des bruits de pas
    private float distanceSinceLastStep;
    private float cryTimer;
    private float nextCryDelay;

    private bool HasAnimation
    {
        get { return animator != null && animator.runtimeAnimatorController != null; }
    }

    public bool CanBeCollected => currentState == AnimalState.Down;

    protected virtual bool CanPanic
    {
        get { return true; }
    }

    // ---------- Player link ----------

    protected bool EnsurePlayer()
    {
        // 1. link to the player (searches at most twice per second)
        if (playerObject == null)
        {
            if (player != null)
            {
                playerObject = player.gameObject;
            }
            else
            {
                if (Time.time < nextPlayerSearchTime) return false;
                nextPlayerSearchTime = Time.time + 0.5f;

                playerObject = GameObject.FindGameObjectWithTag("Player");
                if (playerObject == null) return false;
            }

            playerInfo = playerObject.GetComponentInChildren<IPlayerInfo>();
        }

        // 2. detection point: the horse when mounted, the player on foot
        Transform point = playerInfo != null ? playerInfo.DetectionPoint : null;
        player = point != null ? point : playerObject.transform;
        return true;
    }

    protected PlayerStance CurrentStance
    {
        get { return playerInfo != null ? playerInfo.Stance : PlayerStance.Mounted; }
    }

    protected bool RifleUp
    {
        get { return playerInfo != null && playerInfo.RifleUp; }
    }

    // Freezes the player for a few seconds (the buck's hit).
    protected void StunPlayer(float seconds)
    {
        if (playerInfo != null)
        {
            playerInfo.Stun(seconds);
        }
    }
    
    protected virtual float GetTriggerDistance()
    {
        switch (CurrentStance)
        {
            case PlayerStance.Standing: return animalData.StandingTriggerDistance;
            case PlayerStance.Crouched: return animalData.CrouchedTriggerDistance;
            default: return animalData.MountedTriggerDistance;
        }
    }

    // The GDD rule: on foot = mounted - 3 m, crouched = another -2 m, never under 2 m.
    protected float AdjustForStance(float mountedDistance)
    {
        switch (CurrentStance)
        {
            case PlayerStance.Standing: return mountedDistance - 3f;
            case PlayerStance.Crouched: return Mathf.Max(mountedDistance - 5f, 2f);
            default: return mountedDistance;
        }
    }

    // ---------- Life cycle ----------

    private AudioSource InitSounds(SoundData data, AudioMixerGroup group)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();

        source.outputAudioMixerGroup = group;
        data.SetAllDatas(source);
        data.InitRollOff(source);

        return source;
    }

    protected virtual void Start()
    {
        sourceCry = InitSounds(crySoundData, SoundsManagerScript.instance.ambienceGroup);
        sourceDie = InitSounds(dyingSoundData, SoundsManagerScript.instance.ambienceGroup);
        sourceWalk = InitSounds(walkingSoundData, SoundsManagerScript.instance.ambienceGroup);

        nextCryDelay = Random.Range(5f, 15f);

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        originalScale = transform.localScale;
        renderers = GetComponentsInChildren<Renderer>();

        // ragdoll bones stay asleep while the animal is alive
        ragdollBodies = GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody body in ragdollBodies)
        {
            body.isKinematic = true;
        }

        agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.updateRotation = false;   // our FaceDirection handles the rotation
            agent.speed = animalData.walkSpeed;
        }

        lastPosition = transform.position;
        spawnPosition = transform.position;

        if (HasAnimation)
        {
            animator.SetBool("IsDead", false);
        }
    }

    void Update()
    {
        if (currentState == AnimalState.Down) return;

        cryTimer += Time.deltaTime;

        if (cryTimer >= nextCryDelay)
        {
            PlayCrySound();
            cryTimer = 0;
            nextCryDelay = Random.Range(5, 15);
        }

        if (!EnsurePlayer()) return;    

        // IDLE: roam around, and wait for a trigger
        if (currentState == AnimalState.Idle)
        {
            if (CheckTrigger())
            {
                currentState = AnimalState.Alert;
                alertTimer = 0f;
                ReleaseAgent();    
                //Debug.Log(animalData.animalName + " is now alert!");
            }
            else
            {
                Roam();
            }
        }

        // ALERT: reaction time countdown
        if (currentState == AnimalState.Alert)
        {
            FaceDirection(player.position - transform.position);
            WhileAlert();

            alertTimer += Time.deltaTime;
            if (alertTimer >= reactionDelay)
            {
                fleeDirection = ChooseDirection();

                moveStartPosition = transform.position;
                currentState = AnimalState.Moving;

                stoppedTimer = 0f;
                roamingAfterFlee = false;
                isPanicking = false;

                //Debug.Log(animalData.animalName + " starts moving!");
            }
        }

        // MOVING: run, then stop once the run distance is covered
        if (currentState == AnimalState.Moving)
        {
            Flee();

            float distanceRun = Vector3.Distance(transform.position, moveStartPosition);
            if (distanceRun >= animalData.runDistance)
            {
                currentState = AnimalState.Stopped;
                //Debug.Log(animalData.animalName + " has stopped.");
            }
        }

        if (currentState == AnimalState.Stopped)
        {
            // the player is inside the trigger zone: it runs, and keeps running while he stays inside
            if (CanPanic && CheckTrigger())
            {
                Panic();
            }
            else
            {
                // the player left the zone: it stops running right away
                if (isPanicking) CalmDown();

                stoppedTimer += Time.deltaTime;
                if (stoppedTimer >= roamAfterFleeDelay)
                {
                    if (!roamingAfterFlee)
                    {
                        roamingAfterFlee = true;
                        spawnPosition = transform.position;   // roam around where it stopped
                        hasRoamTarget = false;
                        roamPauseTimer = 0f;
                        ResumeAgent();
                    }

                    Roam();
                }
            }
        }

        UpdateMovementEffects();
    }

    // ---------- Panic (NEW) ----------

    // Runs away from the player. Called every frame while the player is inside the zone.
    private void Panic()
    {
        isPanicking = true;
        ResumeAgent();      // no effect if the agent is already active or there is no NavMesh

        Vector3 away = transform.position - player.position;
        away.y = 0f;
        away.Normalize();

        // with an active agent: it runs around obstacles
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            if (Time.time >= nextPanicPathTime)
            {
                nextPanicPathTime = Time.time + 0.2f;   // no need to recompute the path every frame

                Vector3 wanted = transform.position + away * 6f;
                if (NavMesh.SamplePosition(wanted, out NavMeshHit hit, 4f, NavMesh.AllAreas))
                {
                    agent.speed = animalData.runSpeed;
                    agent.SetDestination(hit.position);
                }
            }
            return;     // cornered: it stays put
        }

        // without an agent: straight run
        transform.position += away * animalData.runSpeed * Time.deltaTime;
    }

    // The player is out of the zone: stop running, rest, then roam again.
    private void CalmDown()
    {
        isPanicking = false;
        stoppedTimer = 0f;          // it rests again before roaming
        roamingAfterFlee = false;   // the roaming restarts around where it calmed down

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.ResetPath();      // the agent stops right now
        }
    }

    // ---------- Roaming ----------

    // Default: roam around the spawn point. Children can replace it.
    protected virtual Vector3 GetRoamCenter()
    {
        return spawnPosition;
    }

    protected virtual void Roam()
    {
        if (animalData.roamRadius <= 0f) return;    // roaming disabled for this animal

        // resting between two walks
        if (roamPauseTimer > 0f)
        {
            roamPauseTimer -= Time.deltaTime;
            return;
        }

        // with a NavMesh: the agent walks around obstacles
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            RoamWithAgent();
            return;
        }

        // without a NavMesh: straight walk
        if (!hasRoamTarget)
        {
            Vector2 offset = Random.insideUnitCircle * animalData.roamRadius;
            roamTarget = GetRoamCenter() + new Vector3(offset.x, 0f, offset.y);
            roamTarget.y = transform.position.y;
            hasRoamTarget = true;
        }

        transform.position = Vector3.MoveTowards(
            transform.position, roamTarget, animalData.walkSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, roamTarget) < 0.1f)
        {
            hasRoamTarget = false;
            roamPauseTimer = animalData.roamPauseTime;
        }
    }

    private void RoamWithAgent()
    {
        if (!hasRoamTarget)
        {
            Vector2 offset = Random.insideUnitCircle * animalData.roamRadius;
            Vector3 wanted = GetRoamCenter() + new Vector3(offset.x, 0f, offset.y);

            // snap the wanted point onto the NavMesh
            if (NavMesh.SamplePosition(wanted, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            {
                agent.speed = animalData.walkSpeed;
                agent.SetDestination(hit.position);
                hasRoamTarget = true;
            }
            return;
        }

        // arrived (or the path is impossible): rest, then choose a new point
        bool arrived = !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f;
        if (arrived || agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            hasRoamTarget = false;
            roamPauseTimer = animalData.roamPauseTime;
        }
    }

    // Gives the movement back to our scripts (flee, ragdoll).
    private void ReleaseAgent()
    {
        if (agent != null && agent.enabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.ResetPath();
            }
            agent.enabled = false;
        }
    }

    private void ResumeAgent()
    {
        if (agent == null || agent.enabled) return;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            agent.enabled = true;
            agent.Warp(hit.position);
            agent.speed = animalData.walkSpeed;
        }
        // else: the animal is off the NavMesh, and it falls back to straight movement
    }

    // ---------- Movement effects ----------

    protected void FaceDirection(Vector3 direction)
    {
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;   // no direction, no rotation

        Quaternion target = Quaternion.LookRotation(direction);
        float t = 1f - Mathf.Exp(-turnSharpness * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, t);
    }

    private void UpdateMovementEffects()
    {
        if (Time.deltaTime <= 0f) return;

        Vector3 moved = transform.position - lastPosition;
        moved.y = 0f;
        float speed = moved.magnitude / Time.deltaTime;

        // turn toward the direction of travel, only when really moving
        if (speed > 0.1f)
        {
            FaceDirection(moved);
            PlayFootstepsSound(speed);
        }

        if (HasAnimation)
        {
            animator.SetFloat("Speed", speed);
        }

        lastPosition = transform.position;
    }

    // ---------- Helpers ----------

    protected float DistanceToPlayer()
    {
        return Vector3.Distance(transform.position, player.position);
    }

    protected Transform FindMarker(string markerName)
    {
        GameObject marker = GameObject.Find(markerName);
        return marker != null ? marker.transform : null;
    }

    // Finds the closest object with a tag, within maxDistance. Returns null if none.
    protected Transform FindNearestWithTag(string tagName, float maxDistance)
    {
        GameObject[] candidates;
        try
        {
            candidates = GameObject.FindGameObjectsWithTag(tagName);
        }
        catch (UnityException)
        {
            // Unity throws this error when the tag does not exist yet
            Debug.LogWarning("The tag '" + tagName + "' does not exist (create it in the Tag dropdown).");
            return null;
        }

        Transform nearest = null;
        float best = maxDistance;
        foreach (GameObject candidate in candidates)
        {
            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance < best)
            {
                best = distance;
                nearest = candidate.transform;
            }
        }
        return nearest;
    }

    // ---------- Behaviour hooks (children can replace them) ----------

    protected virtual bool CheckTrigger()
    {
        if (DistanceToPlayer() <= GetTriggerDistance())
        {
            reactionDelay = animalData.reactionTime;
            return true;
        }
        return false;
    }

    protected virtual void WhileAlert()
    {

    }

    protected virtual void Flee()
    {
        transform.position += fleeDirection * animalData.runSpeed * Time.deltaTime;
    }

    protected virtual Vector3 ChooseDirection()
    {
        Vector3 away = transform.position - player.position;
        away.y = 0f;
        return away.normalized;
    }

    // ---------- Carrying (added by the team) ----------

    public void AttachTo(Transform parent)
    {
        transform.SetParent(parent);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        Vector3 p = parent.lossyScale;
        transform.localScale = new Vector3(
            originalScale.x / p.x,
            originalScale.y / p.y,
            originalScale.z / p.z);
    }

    public void Detach()
    {
        transform.SetParent(null);
        transform.localScale = originalScale;
    }

    public void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers) r.enabled = visible;
    }

    public void SetPhysicsEnabled(bool enabled)
    {
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = enabled;

        foreach (Rigidbody rb in GetComponentsInChildren<Rigidbody>())
            rb.isKinematic = !enabled;
    }

    // ---------- Hit and death ----------

    public void Hit()
    {
        if (currentState == AnimalState.Down) return;

        currentState = AnimalState.Down;
        ReleaseAgent();

        PlayDyingSound();

        // animation if the prefab has one, ragdoll otherwise
        if (HasAnimation)
        {
            animator.SetBool("IsDead", true);
        }
        else
        {
            Ragdoll();
        }

        //Debug.Log(animalData.animalName + " is down!");
    }

    protected virtual void Ragdoll()
    {
        // an Animator would keep controlling the bones and fight the physics
        if (animator != null)
        {
            animator.enabled = false;
        }

        // a shove away from the player, with a little lift
        Vector3 push = Vector3.up * 0.5f;
        if (player != null)
        {
            Vector3 away = transform.position - player.position;
            away.y = 0f;
            push += away.normalized;
        }
        push *= deathPush;

        if (ragdollBodies.Length > 0)
        {
            // CASE 1: Rigidbody on the root and/or on the bones: wake them up
            foreach (Rigidbody body in ragdollBodies)
            {
                body.isKinematic = false;
            }
            ragdollBodies[0].AddForce(push, ForceMode.Impulse);

            // a single body (no bones): tip it over
            if (ragdollBodies.Length == 1)
            {
                ragdollBodies[0].AddTorque(Random.insideUnitSphere * deathPush, ForceMode.Impulse);
            }
        }
        else
        {
            // CASE 2: no Rigidbody at all: the whole object becomes a physics body
            if (GetComponentInChildren<Collider>() == null)
            {
                Debug.LogWarning(animalData.animalName + " has no Collider: it will fall through the floor.");
            }

            Rigidbody body = gameObject.AddComponent<Rigidbody>();
            body.AddForce(push, ForceMode.Impulse);
            body.AddTorque(Random.insideUnitSphere * deathPush, ForceMode.Impulse);
        }
    }

    // Sound Function
    private void PlayCrySound()
    {
        SoundsManagerScript.instance.PlaySFX(sourceCry, crySoundData.PickClip());
    }

    private void PlayDyingSound()
    {
        SoundsManagerScript.instance.PlaySFX(sourceDie, dyingSoundData.PickClip());
    }

    private void PlayFootstepsSound(float speed)
    {
        if (speed < 0.1f)
        {
            distanceSinceLastStep = 0f;
            return;
        }

        distanceSinceLastStep += speed * Time.deltaTime;

        if (distanceSinceLastStep >= stepDistance)
        {
            distanceSinceLastStep -= stepDistance;
            int rand = Random.Range(0, walkingSoundData.Clips.Length);
            SoundsManagerScript.instance.PlaySFX(sourceWalk, walkingSoundData.Clips[rand]);
            //Debug.Log(animalData.walkingSoundData.Clips[rand]);
        }
    }

    public void Collect()
    {
        if (currentState != AnimalState.Down) return;

        Debug.Log(animalData.animalName + " collected!");
        Destroy(gameObject);
    }
}