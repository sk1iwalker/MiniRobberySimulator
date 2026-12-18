using UnityEngine;

public enum WeaponType
{
    Pistol,
    Rifle
}

public enum FireMode
{
    Single,
    Auto
}
[CreateAssetMenu(fileName = "NewWeapon", menuName = "WeaponConfig")]
public class WeaponData : ScriptableObject
{
    [SerializeField] private string weaponName;
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private FireMode fireMode;
    [SerializeField] private GameObject weaponPrefab;

    [SerializeField] private float damage;
    [SerializeField] private float fireRate;
    [SerializeField] private float range;
    [SerializeField] private float spread;

    [SerializeField] private int magazineSize;
    [SerializeField] private float reloadTime;

    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip reloadSound;

    [SerializeField] private Vector3 gripPosition;
    [SerializeField] private Vector3 gripRotation;
    [SerializeField] private GameObject muzzleFlashPrefab;

    public GameObject MuzzleFlashPrefab => muzzleFlashPrefab;
    public Vector3 GripPosition => gripPosition;
    public Vector3 GripRotation => gripRotation;

    public string WeaponName => weaponName;
    public WeaponType WeaponType => weaponType;
    public FireMode FireMode => fireMode;
    public GameObject WeaponPrefab => weaponPrefab;

    public float Damage => damage;
    public float FireRate => fireRate;
    public float Range => range;
    public float Spread => spread;

    public int MagazineSize => magazineSize;
    public float ReloadTime => reloadTime;

    public AudioClip ShootSound => shootSound;
    public AudioClip ReloadSound => reloadSound;
}