using System.Collections;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private WeaponData[] weapons;
    [SerializeField] private Transform weaponHolder;
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private AnimatorController animatorController;
    [SerializeField] private AudioSource audioSource;

    private int currentIndex;
    private int[] ammo;
    private GameObject weaponInstance;
    private Transform muzzlePoint;

    private float nextFireTime;
    private bool isReloading;

    void Start()
    {
       
        ammo = new int[weapons.Length];
        for (int i = 0; i < weapons.Length; i++)
            ammo[i] = weapons[i].MagazineSize;

        Equip(0);
    }

    void Update()
    {
        if (isReloading) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) Equip(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Equip(1);

        WeaponData weapon = weapons[currentIndex];

        if (Input.GetKeyDown(KeyCode.R) && ammo[currentIndex] < weapon.MagazineSize)
        {
            StartCoroutine(Reload());
            return;
        }

        bool fire = weapon.FireMode == FireMode.Auto
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (fire && Time.time >= nextFireTime)
        {
            if (ammo[currentIndex] <= 0)
            {
                StartCoroutine(Reload());
                return;
            }

            nextFireTime = Time.time + weapon.FireRate;
            Shoot(weapon);
        }
    }

    private void Equip(int index)
    {
        if (index < 0 || index >= weapons.Length) return;

        currentIndex = index;
        WeaponData weapon = weapons[currentIndex];

        if (weaponInstance != null)
            Destroy(weaponInstance);

        weaponInstance = Instantiate(weapon.WeaponPrefab, weaponHolder);
        weaponInstance.transform.localPosition = weapon.GripPosition;
        weaponInstance.transform.localRotation = Quaternion.Euler(weapon.GripRotation);

        muzzlePoint = weaponInstance.transform.Find("MuzzlePoint");
        animatorController.SetWeaponType(weapon.WeaponType);
    }

    private void Shoot(WeaponData weapon)
    {
        if (weapon.MuzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(weapon.MuzzleFlashPrefab, muzzlePoint.position, muzzlePoint.rotation, muzzlePoint);
            Destroy(flash, 0.2f);
        }
        ammo[currentIndex]--;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = Physics.Raycast(ray, out RaycastHit hit, weapon.Range)
            ? hit.point
            : ray.GetPoint(weapon.Range);

        Vector3 direction = (targetPoint - muzzlePoint.position).normalized;

        Bullet bullet = Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.LookRotation(direction));
        bullet.Init(weapon.Damage, gameObject);

        animatorController.TriggerShoot();
        audioSource.PlayOneShot(weapon.ShootSound);
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        WeaponData weapon = weapons[currentIndex];

        animatorController.TriggerReload();
        audioSource.PlayOneShot(weapon.ReloadSound);

        yield return new WaitForSeconds(weapon.ReloadTime);

        ammo[currentIndex] = weapon.MagazineSize;
        isReloading = false;
    }
}