using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyBounds : MonoBehaviour
{

    public void OnCollisionEnter(Collision collision)
    {
        Destroy(collision.gameObject);

    }
}
