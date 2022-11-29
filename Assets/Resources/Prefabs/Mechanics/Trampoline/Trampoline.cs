using System;
using UnityEngine;

public class Trampoline : MonoBehaviour {

    [SerializeField] private float Velocity = 60f;
    [SerializeField] private double LandingTimeTreshold = 50d;

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            var mov = other.gameObject.GetComponent<PlayerPCMovement>();
            if (!DelaySince(mov.LastLanding, LandingTimeTreshold) && (mov.VelocityYBeforeLastLanding < 0f)) {
                mov.AddForceY(Velocity);
            }
        }
    }

    private static bool DelaySince(DateTime date, double delayMillis) {
        return (DateTime.Now - date).TotalMilliseconds >= delayMillis;
    }

}
