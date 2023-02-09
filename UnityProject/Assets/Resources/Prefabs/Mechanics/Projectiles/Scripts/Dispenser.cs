using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Dispenser : MonoBehaviour {

    [Header("Dispensing")]
    [SerializeField] private float SpawnDelay = 1f;
    [SerializeField] private float SpawnDelayOffset = 0f;

    [Header("Projectiles")]
    [SerializeField] private GameObject ProjectileSpawnPoint;
    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private Vector3 ProjectileScale = Vector3.one;
    [SerializeField] private float ProjectileSpeed = 1f;
    [SerializeField] private float ProjectileTimeToLive = 10f;
    [SerializeField] private float ProjectileMaxDistance = 10f;

    private Vector3 _direction;

    void Start() {
        _direction = transform.rotation * new Vector3(1f, 0f, 0f);
        StartCoroutine(ShootProjectiles());
    }

    void Update() {
        if (transform.hasChanged) {
            _direction = transform.rotation * new Vector3(1f, 0f, 0f);
        }
    }

    void OnDisable() {
        StopAllCoroutines();
    }

    private IEnumerator ShootProjectiles() {
        for (;;) {
            ShootProjectile();
            yield return new WaitForSeconds(SpawnDelay + Random.Range(0f, SpawnDelayOffset));
        }
    }

    public void ShootProjectile() {
        // instantiate projectile and set scale
        var projectile = Instantiate(ProjectilePrefab, ProjectileSpawnPoint.transform.position, transform.rotation, transform);
        projectile.transform.localScale = ProjectileScale;

        // ignore collision between dispenser and created projectile (otherwise it sometimes goes in a wrong direction on start)
        Physics.IgnoreCollision(projectile.GetComponent<Collider>(), GetComponent<Collider>());

        // pass properties and start projectile
        var proj = projectile.GetComponent<Projectile>();
        proj.InitAndStart(_direction, ProjectileSpeed, ProjectileTimeToLive, ProjectileMaxDistance);

    }

}
