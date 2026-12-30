using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class WeaponViewModel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerShooting playerShooting;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform weaponModel;
    [SerializeField] private Transform sightPoint;

    [Header("Raise animation")]
    [SerializeField] private Vector3 holsteredOffset = new Vector3(0f, -0.6f, 0f);

    [Header("Aim animation")]
    [SerializeField] private Vector3 aimExtraOffset = Vector3.zero;
    [SerializeField] private float aimTransitionDuration = 0.15f;

    [Header("Reload animation")]
    [SerializeField] private Vector3 reloadOffset = new Vector3(0f, -0.25f, 0f);
    [SerializeField] private Vector3 reloadRotation = new Vector3(35f, 0f, -15f);
    [SerializeField]
    private AnimationCurve reloadCurve = new AnimationCurve(
        new Keyframe(0f, 0f),
        new Keyframe(0.2f, 1f),
        new Keyframe(0.8f, 1f),
        new Keyframe(1f, 0f));

    private Volume globalVolume;
    private LensDistortion lensDistortion;
    private ChromaticAberration chromaticAberration;

    private Vector3 drawnLocalPosition;
    private Quaternion drawnLocalRotation;
    private Vector3 aimLocalOffset;
    private WeaponState currentState = WeaponState.Holstered;
    private float raiseProgress;
    private float targetProgress;
    private float reloadElapsed;
    private float aimProgress;

    private void Awake()
    {
        drawnLocalPosition = weaponModel.localPosition;
        drawnLocalRotation = weaponModel.localRotation;
        aimLocalOffset = ComputeAimLocalOffset();
        ApplyPose();
        weaponModel.gameObject.SetActive(false);
    }

    private void Start()
    {
        globalVolume = FindFirstObjectByType<Volume>();

        globalVolume.profile.TryGet(out lensDistortion);
        globalVolume.profile.TryGet(out chromaticAberration);
    }

    private void OnEnable()
    {
        playerShooting.StateChanged += HandleStateChanged;
    }

    private void OnDisable()
    {
        playerShooting.StateChanged -= HandleStateChanged;
    }

    private void Update()
    {
        UpdateRaise();
        UpdateReload();
        UpdateAim();
        ApplyPose();
        UpdateVisibility();
    }

    private void HandleStateChanged(WeaponState newState)
    {
        currentState = newState;
        targetProgress = newState == WeaponState.Holstered ? 0f : 1f;
    }

    private Vector3 ComputeAimLocalOffset()
    {
        Transform cameraTransform = playerCamera.transform;
        Vector3 sightInCameraSpace = cameraTransform.InverseTransformPoint(sightPoint.position);
        Vector3 centeringInCameraSpace = new Vector3(-sightInCameraSpace.x, -sightInCameraSpace.y, 0f);
        Vector3 centeringInWorld = cameraTransform.TransformVector(centeringInCameraSpace);

        return weaponModel.parent.InverseTransformVector(centeringInWorld) + aimExtraOffset;
    }

    private void UpdateRaise()
    {
        float raiseSpeed = Time.deltaTime / playerShooting.Data.DrawDuration;
        raiseProgress = Mathf.MoveTowards(raiseProgress, targetProgress, raiseSpeed);
    }

    private void UpdateReload()
    {
        reloadElapsed = currentState == WeaponState.Reloading ? reloadElapsed + Time.deltaTime : 0f;
    }

    private void UpdateAim()
    {
        float targetAimProgress = playerShooting.IsAiming ? 1f : 0f;
        float aimSpeed = Time.deltaTime / aimTransitionDuration;
        aimProgress = Mathf.MoveTowards(aimProgress, targetAimProgress, aimSpeed);
        lensDistortion.intensity.value = Mathf.Lerp(0.05f, 0.3f, aimProgress);
        chromaticAberration.intensity.value = Mathf.Lerp(0.05f, 0.3f, aimProgress);
    }

    private void ApplyPose()
    {
        float reloadWeight = ComputeReloadWeight();
        float smoothAimProgress = Mathf.SmoothStep(0f, 1f, aimProgress);

        Vector3 raisePosition = holsteredOffset * (1f - raiseProgress);
        Vector3 reloadPosition = reloadOffset * reloadWeight;
        Vector3 aimPosition = aimLocalOffset * smoothAimProgress;
        Quaternion reloadTilt = Quaternion.Euler(reloadRotation * reloadWeight);

        weaponModel.localPosition = drawnLocalPosition + raisePosition + reloadPosition + aimPosition;
        weaponModel.localRotation = drawnLocalRotation * reloadTilt;
    }

    private float ComputeReloadWeight()
    {
        if (currentState != WeaponState.Reloading)
        {
            return 0f;
        }

        float normalizedTime = reloadElapsed / playerShooting.Data.ReloadDuration;
        return reloadCurve.Evaluate(normalizedTime);
    }

    private void UpdateVisibility()
    {
        bool shouldBeVisible = targetProgress > 0f || raiseProgress > 0f;

        if (weaponModel.gameObject.activeSelf != shouldBeVisible)
        {
            weaponModel.gameObject.SetActive(shouldBeVisible);
        }
    }
}