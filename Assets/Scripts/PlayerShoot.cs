using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float shootFrequency;
    [SerializeField] private float shootForce;

    private float timer = 0;
    private GameObject tempBullet; 


    void Update()
    {
        if(Input.touchCount > 0)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (shootFrequency <= 0)
            return;

        timer += Time.deltaTime;
        if(timer>= 1/shootFrequency)
        {
            tempBullet = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
            tempBullet.GetComponent<Rigidbody>().AddForce(spawnPoint.forward * shootForce);
            tempBullet.GetComponent<Bullet>().SetBullet(Bullet.BulletInitiator.PLAYER, 20);

            AudioManager.instance.PlaySFX("fire");

            Destroy(tempBullet, 5);

            timer = 0;
        }
    }
}
