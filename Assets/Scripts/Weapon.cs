using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Bullet bulletPrefab;
    public Transform firePoint;
    public float damage = 2f;
    public float shotsPerSecond = 5f;

    float nextShotTime;

    public void Shoot()
    {
        if (Time.time >= nextShotTime)
        {
            Bullet newBullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            newBullet.damage = damage;

            nextShotTime = Time.time + 1f / shotsPerSecond;
        }
    }
}
