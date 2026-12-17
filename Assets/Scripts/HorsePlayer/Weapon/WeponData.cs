using UnityEngine;

[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Scriptable Objects/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string displayName = "Rifle";

    [Header("Damage")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float range = 9f;
    [SerializeField] private float hitForce = 100f;

    [Header("Handling")]
    [SerializeField] private float fireInterval = 0.25f;
    [SerializeField] private float drawDuration = 1.2f;
    [SerializeField] private float reloadDuration = 1.5f;

    [Header("Ammo")]
    [SerializeField] private int magazineSize = 3;
    [SerializeField] private int startingReserveAmmo = 6;
    [SerializeField] private int maxReserveAmmo = 12;

    [Header("Aim")]
    [SerializeField] private float defaultFieldOfView = 60f;
    [SerializeField] private float aimFieldOfView = 30f;
    [SerializeField] private float aimTransitionSpeed = 60f;

    [Header("Sounds")]
    [SerializeField] private SoundData fireSound;
    [SerializeField] private SoundData dryFireSound;
    [SerializeField] private SoundData drawSound;
    [SerializeField] private SoundData holsterSound;
    [SerializeField] private SoundData chickChickSound;
    [SerializeField] private SoundData reloadSound;
    [SerializeField] private SoundData aimSound;

    [Header("Debug")]
    [SerializeField] private float shotEffectDuration = 0.07f;

    public string DisplayName => displayName;
    public int Damage => damage;
    public float Range => range;
    public float HitForce => hitForce;
    public float FireInterval => fireInterval;
    public float DrawDuration => drawDuration;
    public float ReloadDuration => reloadDuration;
    public int MagazineSize => magazineSize;
    public int StartingReserveAmmo => startingReserveAmmo;
    public int MaxReserveAmmo => maxReserveAmmo;
    public float DefaultFieldOfView => defaultFieldOfView;
    public float AimFieldOfView => aimFieldOfView;
    public float AimTransitionSpeed => aimTransitionSpeed;
    public float ShotEffectDuration => shotEffectDuration;
    public SoundData FireSound => fireSound;
    public SoundData DryFireSound => dryFireSound;
    public SoundData DrawSound => drawSound;
    public SoundData HolsterSound => holsterSound;
    public SoundData ChickChickSound => chickChickSound;
    public SoundData ReloadSound => reloadSound;
    public SoundData AimSound => aimSound;
}