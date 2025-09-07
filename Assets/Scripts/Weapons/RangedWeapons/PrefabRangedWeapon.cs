using System.Collections;
using UnityEngine;

// Todo : Create bulletPrefab as a list so that the weapon can shoot various types of bullets.
// Todo : Better to create a class/ enum for the bullet data like clipsize delay, etc.
// Todo : 
public class PrefabRangedWeapon : MonoBehaviour, IRangedWeapon
{
    [SerializeField] private BulletData bulletData;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject bullet;
    private ObjectPooler objectPooler;

    private int currAmmo;
    private float lastFireTime;
    private float bulletLifetime;
    private bool isReloading;

    void Start()
    {
        objectPooler = ObjectPooler.instance;
        objectPooler.CreatePool("Bullet1", bullet, bulletData.clipSize * 5);
        currAmmo = bulletData.clipSize;
        lastFireTime = 0;
        bulletLifetime = bulletData.range / bulletData.speed;
        isReloading = false;
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && CanShoot())
            Shoot();
    }

    private bool CanShoot()
    {
        return !isReloading && currAmmo > 0 && Time.time >= lastFireTime + (bulletData.fireDelay);
    }

    public void Shoot()
    {
        Debug.Log("Shooting!");
        GameObject bullet = objectPooler.SpawnFromPool("Bullet1", firePoint.position, firePoint.rotation);

        if (bullet != null)
        {   
            Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
            IBullet bulletScript = bullet.GetComponent<IBullet>();

            bulletScript.SetLifetime(bulletLifetime);

            if (bulletRb != null)
            {
                bulletRb.linearVelocity = Vector2.zero;
                bulletRb.linearVelocity = firePoint.right * bulletData.speed;
            }
        }

        currAmmo--;
        lastFireTime = Time.time;

        if (currAmmo <= 0)
            StartCoroutine(Reload());
    }

    private IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(bulletData.reloadTime);
        currAmmo = bulletData.clipSize;
        isReloading = false;
    }
} 