using System.Collections;
using UnityEngine;

public class Dispenser : ProjectileCreation {

    private Vector3 Direction;

    protected override void Start() {
        base.Start();

        Direction = new Vector3(1, 0, 0);
        Direction = transform.rotation * Direction;

        StartCoroutine(ShootProjectiles());
    }

    void Update() {
        if (transform.hasChanged) {
            Direction = new Vector3(1, 0, 0);
            Direction = transform.rotation * Direction;
        }
    }

    protected override IEnumerator ShootProjectiles() {
        for (; ; ) {
            CreateProjectile(Direction);
            yield return new WaitForSeconds(SpawnDelay + Random.Range(0f, SpawnDelayOffset));
        }
    }
}
