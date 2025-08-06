using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Range(0, .3f)]
    [SerializeField] private float touchSpeed = 0.5f;
    [SerializeField] private Camera cam;

    private Rigidbody playerBody;
    private Vector3 worldPos;
    private Vector3 touchPos;
    private float playerZ;

    void Start()
    {
        playerBody = GetComponent<Rigidbody>();
        playerZ = cam.transform.position.y - playerBody.transform.position.y;
    }

    void FixedUpdate()
    {
        if (!cam || !playerBody)
            return;

        if(Input.touchCount > 0)
        {
            touchPos = Input.GetTouch(0).position;
            touchPos.z = playerZ;
            worldPos = cam.ScreenToWorldPoint(touchPos);

            MovePlayer(worldPos);
        }
    }

    private void MovePlayer(Vector3 target)
    {
        playerBody.MovePosition(Vector3.Lerp(playerBody.position, target, touchSpeed));
    }
}
