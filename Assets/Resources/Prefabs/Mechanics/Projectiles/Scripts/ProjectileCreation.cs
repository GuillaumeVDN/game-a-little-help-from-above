using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProjectileCreation : MonoBehaviour {

    [SerializeField] protected GameObject ProjectilePrefab;
    [SerializeField] protected float ProjectileSpeed = 1f;
    [SerializeField] protected float ProjectileTimeToLive = 10f;
    [SerializeField] protected float ProjectileMaxDistance = 10f;
    [SerializeField] protected float TimeBetweenProjectiles = 1f;
    [SerializeField] protected float ProjectileDamage = 1f;

    [SerializeField] protected GameObject _projectileSpawnPoint;

    protected abstract IEnumerator ShootProjectiles();
    
    /// <Summary>
    /// Spawn a projectile with a given direction
    /// </Summary>
    protected void CreateProjectile(Vector3 Direction) {
        // create projectile
        GameObject projectile = Instantiate(ProjectilePrefab, _projectileSpawnPoint.transform.position, transform.rotation);

        // ignore collisions between dispenser and projectile
        Physics.IgnoreCollision(projectile.GetComponent<Collider>(), GetComponent<Collider>());
        Physics.IgnoreCollision(projectile.GetComponent<Collider>(), _projectileSpawnPoint.GetComponent<Collider>());

        // get projectile manager
        Projectile projectileScript = projectile.GetComponent<Projectile>();

        // set projectile attributes
        projectileScript.Direction = Direction;
        projectileScript.Speed = ProjectileSpeed;
        projectileScript.TimeToLive = ProjectileTimeToLive;
        projectileScript.MaxDistance = ProjectileMaxDistance;
        projectileScript.ParentDispenser = gameObject;
        projectileScript.Damage = ProjectileDamage;
    }

}
