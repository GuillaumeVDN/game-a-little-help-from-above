using System;
using UnityEngine;

public class Trampoline : MonoBehaviour {

    /*private const double LANDING_TRESHOLD = 250f;

    public float Multiplier = 1.1f;
    public float MinVelocity = 2.5f;

    void OnTriggerStay(Collider other) {
        var mov = other.gameObject.GetComponent<PlayerPCMovement>();
        if (mov && mov.VelocityY < 0f) {
            var diff = (DateTime.Now - mov.LastLanding).TotalMilliseconds;
            if (diff < LANDING_TRESHOLD) {
                mov.VelocityY = Mathf.Max(-mov.VelocityY * Multiplier, MinVelocity);
            }
        }
    }*/

}
