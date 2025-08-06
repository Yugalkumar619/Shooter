using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{

    [SerializeField] private int playerHealth = 100;
    [SerializeField] private GameObject destoyParticle;

    void Start()
    {
        GameManager.instance.DisplayHealth(playerHealth);
    }


    public void ReduceHealth(int reductionAmount)
    {
        playerHealth -= reductionAmount;

        if (playerHealth <= 0)
        {
            Instantiate(destoyParticle, transform.position, transform.rotation);
            Destroy(gameObject);

            // Game Over
            GameManager.instance.GameOver();
        }
        else
        {
            GameManager.instance.DisplayHealth(playerHealth);
        }
    }

    private void OnCollisionEnter(Collision collisioin)
    {
        if(collisioin.gameObject.CompareTag("Enemy"))
        {
            // Reduce max health
            ReduceHealth(10);
        }
    }
}
