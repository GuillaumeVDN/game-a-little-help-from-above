using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileMovementNoGravity : MonoBehaviour
{
    public Vector3 Direction;
    public float Speed;

    void Update()
    {
        transform.position += Direction * Speed;
    }
}
