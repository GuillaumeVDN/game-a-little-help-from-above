using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileCreation : MonoBehaviour {

    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private float ProjectileSpeed = 1f;
    [SerializeField] private float ProjectileTimeToLive = 10f;
    [SerializeField] private float ProjectileMaxDistance = 10f;
    [SerializeField] private float TimeBetweenProjectiles = 1f;
    [SerializeField] private float ProjectileDamage = 1f;

    private GameObject _projectileSpawnPoint;
    
    void Start() {
        // get projectile spawn point
        _projectileSpawnPoint = transform.Find("ProjectileSpawnPoint").gameObject;

        // default direction
        Vector3 Direction = new Vector3(1, 0, 0);

        // rotate direction like dispenser's direction
        Direction = transform.rotation * Direction;

        // start shooting
        StartCoroutine(ShootProjectiles(Direction));
    }

    private IEnumerator ShootProjectiles(Vector3 Direction) {
        for (;;) {
            // create projectile
            GameObject projectile = Instantiate(ProjectilePrefab, _projectileSpawnPoint.transform.position, transform.rotation);

            // ignore collisions between dispenser and projectile
            Physics.IgnoreCollision(projectile.GetComponent<Collider>(), GetComponent<Collider>());
            Physics.IgnoreCollision(projectile.GetComponent<Collider>(), _projectileSpawnPoint.GetComponent<Collider>());

            // get projectile manager
            ProjectileManager ProjectileManager = projectile.GetComponent<ProjectileManager>();

            // set projectile attributes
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
