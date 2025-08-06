using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float enemySpeed;

    private Rigidbody enemyBody;
    private Vector3 nextPosition;

    public void SetSpeed(float speed)
    {
        enemySpeed = speed;
    }

    public float GetSpeed()
    {
        return enemySpeed;
    }

    void Start()
    {
        enemyBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        nextPosition = enemyBody.position + enemyBody.transform.forward * enemySpeed * Time.deltaTime;
        Move(nextPosition);
    }

    void Move(Vector3 target)
    {
        enemyBody.MovePosition(target);
    }
}
