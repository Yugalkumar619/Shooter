using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    [SerializeField] private GameObject bulletHitParticle;
    [SerializeField] private int bulletDamage = 20;
    [SerializeField] private Material bulletMaterialEnemy;
    [SerializeField] private Material bulletMaterialPlayer;
    [SerializeField] private MeshRenderer bulletMeshRenderer;

    public enum BulletInitiator
    {
        ENEMY,
        PLAYER
    }

    private BulletInitiator initiator;

    public void SetBullet(BulletInitiator bulletInitiator, int damage)
    {
        bulletDamage = damage;
        initiator = bulletInitiator;
        bulletMeshRenderer.material = initiator == BulletInitiator.ENEMY ? bulletMaterialEnemy : bulletMaterialPlayer;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy")  && initiator.Equals(BulletInitiator.PLAYER))
        {
            // destory the enemy
            other.GetComponent<Enemy>().ReduceHealth(bulletDamage);

            // add score
            GameManager.instance.AppendScore(1);
        }
        else if(other.gameObject.CompareTag("Player")  && initiator.Equals(BulletInitiator.ENEMY))
        {
            // reduce health or game over
            other.GetComponent<Player>().ReduceHealth(bulletDamage);
        }

        // Initiate a simple puff particle 
        Instantiate(bulletHitParticle, transform.position, transform.rotation);
        Destroy(gameObject);
    }

    
}
