using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCreation : MonoBehaviour
{
    public GameObject ProjectilePrefab;
    public float ProjectileSpeed = 1f;

    public float ProjectileTimeToLive = 10f;
    public float ProjectileMaxDistance = 10f;

    public float TimeBetweenProjectiles = 1f;

    public float ProjectileDamage = 1f;

    private GameObject ProjectileSpawnPoint;
    
    void Start()
    {
        //get projectile spawn point
        ProjectileSpawnPoint = transform.Find("ProjectileSpawnPoint").gameObject;

        //default direction
        Vector3 Direction = new Vector3(1, 0, 0);

        //rotate direction like dispenser's direction
        Direction = transform.rotation * Direction;

        //start shooting
        StartCoroutine(ShootProjectiles(Direction));
    }

    IEnumerator ShootProjectiles(Vector3 Direction) {
        for(; ; ) {
            //create projectile
            GameObject projectile = Instantiate(ProjectilePrefab, ProjectileSpawnPoint.transform.position, transform.rotation);

            //ignore collisions between dispenser and projectile
            Physics.IgnoreCollision(projectile.GetComponent<Collider>(), GetComponent<Collider>());
            Physics.IgnoreCollision(projectile.GetComponent<Collider>(), ProjectileSpawnPoint.GetComponent<Collider>());

            //get projectile manager
            ProjectileManager ProjectileManager = projectile.GetComponent<ProjectileManager>();

            //set projectile attributes
            ProjectileManager.Direction = Direction;
            ProjectileManager.Speed = ProjectileSpeed;
            ProjectileManager.TimeToLive = ProjectileTimeToLive;
            ProjectileManager.MaxDistance = ProjectileMaxDistance;
            ProjectileManager.ParentDispenser = gameObject;
            ProjectileManager.Damage = ProjectileDamage;

            yield return new WaitForSeconds(TimeBetweenProjectiles);
        }
    }
}
