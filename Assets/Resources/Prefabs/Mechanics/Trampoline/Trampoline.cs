using System;
using UnityEngine;

public class Trampoline : MonoBehaviour {

    /*
    [SerializeField] private float Multiplier = 1.1f;
    [SerializeField] private float MinVelocity = 2.5f;
    [SerializeField] private float LandingTimeTreshold = 250f;

    void OnTriggerStay(Collider other) {
        var mov = other.gameObject.GetComponent<PlayerPCMovement>();
        if (mov && mov.VelocityY < 0f) {
            var diff = (DateTime.Now - mov.LastLanding).TotalMilliseconds;
            if (diff < LandingTimeTreshold) {
                mov.VelocityY = Mathf.Max(-mov.VelocityY * Multiplier, MinVelocity);
            }
        }
    }*/

}
