using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ProjectileCreation : MonoBehaviour {

    [Header("Dispensing")]
    [SerializeField] protected float SpawnDelay = 1f;
    [SerializeField] protected float SpawnDelayOffset = 0f;

    [Header("Projectiles")]
    [SerializeField] protected GameObject ProjectileSpawnPoint;
    [SerializeField] protected GameObject ProjectilePrefab;
    [SerializeField] protected Vector3 ProjectileScale = Vector3.one;
    [SerializeField] protected float ProjectileSpeed = 1f;
    [SerializeField] protected float ProjectileDamage = 1f;
    [SerializeField] protected float ProjectileTimeToLive = 10f;
    [SerializeField] protected float ProjectileMaxDistance = 10f;

    protected abstract IEnumerator ShootProjectiles();
    protected CheckpointManager CheckpointManager;
    
    protected virtual void Start() {
        CheckpointManager = FindObjectOfType<CheckpointManager>();
    }

    /// <Summary>
    /// Spawn a projectile with a given direction
    /// </Summary>
    protected void CreateProjectile(Vector3 Direction) {
        // create projectile
        GameObject projectile = Instantiate(ProjectilePrefab, ProjectileSpawnPoint.transform.position, transform.rotation);
        projectile.transform.localScale = ProjectileScale;
        projectile.transform.parent = transform;

        // ignore collisions between dispenser and projectile
        Physics.IgnoreCollision(projectile.GetComponent<Collider>(), GetComponent<Collider>());
        Physics.IgnoreCollision(projectile.GetComponent<Collider>(), ProjectileSpawnPoint.GetComponent<Collider>());

        // get projectile manager
        Projectile projectileScript = projectile.GetComponent<Projectile>();

        // set projectile attributes
        projectileScript.Direction = Direction;
        projectileScript.Speed = ProjectileSpeed;
        projectileScript.TimeToLive = ProjectileTimeToLive;
        projectileScript.MaxDistance = ProjectileMaxDistance;
        projectileScript.ParentDispenser = gameObject;
        projectileScript.Damage = ProjectileDamage;
        projectileScript.CheckpointManager = CheckpointManager;
    }

}
