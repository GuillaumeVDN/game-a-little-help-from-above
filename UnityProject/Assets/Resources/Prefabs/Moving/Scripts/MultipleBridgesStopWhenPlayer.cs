using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultipleBridgesStopWhenPlayer : MonoBehaviour {

    [SerializeField] private List<StopMovementWhenPlayer> StopMovementScripts;

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            foreach (StopMovementWhenPlayer move in StopMovementScripts) {
                move.DeactivateMovement();
            }
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            foreach (StopMovementWhenPlayer move in StopMovementScripts) {
                move.ActivateMovement();
            }
        }
    }
}
