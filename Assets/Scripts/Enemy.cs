using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int enemyHealth;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject destroyParticle;
    [SerializeField] private Vector2 bulletTime;
    [SerializeField] private Image healthUI;

    private GameObject tempBullet;
    private EnemyMovement enemyMove;
    private float startHealth;

    private void Start()
    {
        enemyMove = GetComponent<EnemyMovement>();
        StartCoroutine(ShootBullets());
    }

    private void SetHealth(int value)
    {
        enemyHealth = value;
        startHealth = enemyHealth;
        UpdateHealthUI(1);
    }

    public void ReduceHealth(int reductionAmount)
    {
        enemyHealth -= reductionAmount;
        UpdateHealthUI((float)enemyHealth / (float)startHealth);
        if(enemyHealth <= 0 )
        {
            Instantiate(destroyParticle, transform.position, transform.rotation);
            AudioManager.instance.PlaySFX("explode");
            Destroy(gameObject);
        }
    }

    private IEnumerator ShootBullets()
    {
        while (gameObject.activeSelf)
        {
            yield return new WaitForSeconds(Random.Range(bulletTime.x, bulletTime.y));
            tempBullet = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
            tempBullet.GetComponent<Bullet>().SetBullet(Bullet.BulletInitiator.ENEMY, 20);
            tempBullet.GetComponent<Rigidbody>().AddForce(
                spawnPoint.forward * enemyMove.GetSpeed() * 2, ForceMode.VelocityChange);
            AudioManager.instance.PlaySFX("fire");
            Destroy(tempBullet, 5);
        }
    }

    void UpdateHealthUI(float value)
    {
        healthUI.fillAmount = value;
    }
}
