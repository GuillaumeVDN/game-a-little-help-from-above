using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCreationNoGravity : MonoBehaviour
{
    public GameObject ProjectilePrefab;
    public float ProjectileSpeed = 2;
    
    void Start()
    {
        Vector3 Direction = new Vector3(1, 0, 0);
        Direction = Vector3.RotateTowards(Direction, new Vector3(transform.rotation.x, transform.rotation.y, transform.rotation.z), 7, 7);
        StartCoroutine(ShootProjectiles(Direction));
    }

    IEnumerator ShootProjectiles(Vector3 Direction) {
        for(; ; ) {
            GameObject projectile = Instantiate(ProjectilePrefab, transform.position, transform.rotation);
            projectile.GetComponent<ProjectileMovementNoGravity>().Direction = Direction;
            projectile.GetComponent<ProjectileMovementNoGravity>().Speed = ProjectileSpeed;
            yield return new WaitForSeconds(.5f);
        }
    }
}
