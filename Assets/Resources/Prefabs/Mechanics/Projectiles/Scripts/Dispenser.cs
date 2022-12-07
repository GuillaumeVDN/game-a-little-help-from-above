using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dispenser : ProjectileCreation {

    private Vector3 Direction;

    void Start() {
        // default direction
        Direction = new Vector3(1, 0, 0);

        // rotate direction like dispenser's direction
        Direction = transform.rotation * Direction;

        // start shooting
        StartCoroutine(ShootProjectiles());
    }

    protected override IEnumerator ShootProjectiles() {
        for (; ; ) {

            CreateProjectile(Direction);

            yield return new WaitForSeconds(TimeBetweenProjectiles);
        }
    }
}
