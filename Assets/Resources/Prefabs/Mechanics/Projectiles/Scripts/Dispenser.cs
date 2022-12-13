using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dispenser : ProjectileCreation {

    private Vector3 Direction;

    protected override void Start() {
        base.Start();

        // default direction
        Direction = new Vector3(1, 0, 0);

        // rotate direction like dispenser's direction
        Direction = transform.rotation * Direction;

        // start shooting
        StartCoroutine(ShootProjectiles());
    }

    void Update() {
        if (transform.hasChanged) {
            // default direction
            Direction = new Vector3(1, 0, 0);

            // rotate direction like dispenser's direction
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
