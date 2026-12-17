using System;
using System.Collections;
using UnityEngine;

public enum WeaponState
{
    Holstered,
    Drawing,
    Drawn,
    Reloading
}

public class PlayerShooting : MonoBehaviour
{
    public event Action<WeaponState> StateChanged;

    [Header("Weapon")]
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private WeaponAmmo weaponAmmo;
    [SerializeField] private Transform gunEnd;
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject flashObject;

    [Header("References")]
    [SerializeField] private LineRenderer laserLine;

    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerController playerController;

    private Controls controls;
    private WeaponState state = WeaponState.Holstered;
    private WaitForSeconds shotEffectWait;
    private float drawRemaining;
    private float reloadRemaining;
    private float nextFireTime;
    private float currentFieldOfView;
    private bool isWaitingForAttackRelease;
    private bool playOnce = false;

    public WeaponState State => state;
    public bool IsAiming => state == WeaponState.Drawn && !playerController.IsSprinting && controls.Player.Aim.IsPressed();
    public WeaponData Data => weaponData;
    public WeaponAmmo Ammo => weaponAmmo;

    private AudioSource source;

    private void Awake()
    {
        controls = new Controls();
        KeyBindingStorage.Load(controls.asset);
        shotEffectWait = new WaitForSeconds(weaponData.ShotEffectDuration);
        currentFieldOfView = weaponData.DefaultFieldOfView;
        weaponAmmo.Initialize(weaponData);
    }

    private void Start()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = SoundsManagerScript.instance.SFXGroup;
    }

    private void OnEnable()
    {
        KeyBindingStorage.Load(controls.asset);
        KeyBindingStorage.BindingsChanged += ReloadBindings;

        controls.Player.Enable();
        isWaitingForAttackRelease = true;
    }

    private void OnDisable()
    {
        KeyBindingStorage.BindingsChanged -= ReloadBindings;
        controls.Player.Disable();
    }

    private void OnDestroy()
    {
        controls.Dispose();
    }

    private void Update()
    {
        if (PauseManager.IsPaused)
        {
            return;
        }
        HandleDrawInput();
        UpdateDrawTimer();
        UpdateReloadTimer();
        UpdateAim();
        HandleFireInput();
        ReloadWeapon();
    }

    private void HandleDrawInput()
    {
        if (!controls.Player.DrawHolster.WasPressedThisFrame())
        {
            return;
        }

        if (state == WeaponState.Holstered)
        {
            StartDraw();
        }
        else
        {
            Holster();
        }
    }

    private void StartDraw()
    {
        drawRemaining = weaponData.DrawDuration;
        PlaySound(weaponData.DrawSound);
        SetState(WeaponState.Drawing);
    }

    private void Holster()
    {
        drawRemaining = 0f;
        reloadRemaining = 0f;
        PlaySound(weaponData.HolsterSound);
        SetState(WeaponState.Holstered);
    }

    private void ChickChick()
    {
        PlaySound(weaponData.ChickChickSound);
    }

    private void UpdateDrawTimer()
    {
        if (state != WeaponState.Drawing)
        {
            return;
        }

        drawRemaining -= Time.deltaTime;

        if (drawRemaining <= 0f)
        {
            SetState(WeaponState.Drawn);
        }
    }

    private void StartReload()
    {
        reloadRemaining = weaponData.ReloadDuration;
        PlaySound(weaponData.ReloadSound);
        SetState(WeaponState.Reloading);
    }

    private void UpdateReloadTimer()
    {
        if (state != WeaponState.Reloading)
        {
            return;
        }

        reloadRemaining -= Time.deltaTime;

        if (reloadRemaining <= 0f)
        {
            weaponAmmo.Reload();
            SetState(WeaponState.Drawn);
        }
    }

    private void SetState(WeaponState newState)
    {
        state = newState;
        StateChanged?.Invoke(state);
    }

    private void UpdateAim()
    {
        bool isAiming = state == WeaponState.Drawn && controls.Player.Aim.IsPressed();
        AimingSound(isAiming);
        float targetFieldOfView = isAiming ? weaponData.AimFieldOfView : weaponData.DefaultFieldOfView;

        currentFieldOfView = Mathf.MoveTowards(currentFieldOfView, targetFieldOfView, weaponData.AimTransitionSpeed * Time.deltaTime);
        playerCamera.fieldOfView = currentFieldOfView;
    }

    private void AimingSound(bool isAiming)
    {
        if (isAiming && !playOnce)
        {
            PlaySound(weaponData.AimSound);
            playOnce = true;
        }
        else if (!isAiming)
        {
            playOnce = false;
        }
    }

    private void HandleFireInput()
    {
        if (PauseManager.IsPaused)
        {
            isWaitingForAttackRelease = true;
            return;
        }

        if (!controls.Player.Attack.IsPressed())
        {
            isWaitingForAttackRelease = false;
            return;
        }

        if (isWaitingForAttackRelease)
        {
            return;
        }

        if (state != WeaponState.Drawn || playerController.IsSprinting || Time.time < nextFireTime)
        {
            return;
        }

        if (!weaponAmmo.TryConsumeRound())
        {
            HandleEmptyMagazine();
            return;
        }

        Fire();
    }

    private void HandleEmptyMagazine()
    {
        if (weaponAmmo.CanReload)
        {
            StartReload();
            return;
        }

        nextFireTime = Time.time + weaponData.FireInterval;
        PlaySound(weaponData.DryFireSound);
    }

    private void ReloadWeapon()
    {
        if (controls.Player.Reload.IsPressed() && state == WeaponState.Drawn)
        {
            StartReload();
        }
    }

    private void Fire()
    {
        nextFireTime = Time.time + weaponData.FireInterval;
        playerController.AddRecoil();
        PlaySound(weaponData.FireSound);
        StartCoroutine(PlayChickChick());
        StartCoroutine(ShotEffect());

        Vector3 rayOrigin = playerCamera.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0f));
        Vector3 rayDirection = playerCamera.transform.forward;

        laserLine.SetPosition(0, gunEnd.position);

        if (Physics.Raycast(rayOrigin, rayDirection, out RaycastHit raycastHit, weaponData.Range))
        {
            laserLine.SetPosition(1, raycastHit.point);
            ApplyHit(raycastHit);
        }
        else
        {
            laserLine.SetPosition(1, rayOrigin + rayDirection * weaponData.Range);
        }
    }

    private void ApplyHit(RaycastHit raycastHit)
    {
        ShootableThing shootableThing = raycastHit.collider.GetComponent<ShootableThing>();

        if (shootableThing != null)
        {
            shootableThing.Damage(weaponData.Damage);
        }

        if (raycastHit.rigidbody != null)
        {
            raycastHit.rigidbody.AddForce(-raycastHit.normal * weaponData.HitForce);
        }
    }

    private void PlaySound(SoundData soundData)
    {
        soundData.SetAllDatas(source);
        SoundsManagerScript.instance.PlaySFX(source, soundData.PickClip());
    }

    private IEnumerator ShotEffect()
    {
        laserLine.enabled = true;
        flashObject.SetActive(true);
        muzzleFlash.Play();
        yield return shotEffectWait;
        laserLine.enabled = false;
        flashObject.SetActive(false);
    }
    private void ReloadBindings()
    {
        KeyBindingStorage.Load(controls.asset);
    }
    private IEnumerator PlayChickChick()
    {
        yield return new WaitForSeconds(weaponData.FireInterval - weaponData.ChickChickSound.Clips[0].length);

        ChickChick();
    }

    public WeaponAmmo WeaponAmmo => weaponAmmo;
}