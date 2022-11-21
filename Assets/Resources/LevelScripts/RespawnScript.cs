using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnScript : MonoBehaviour
{
    public Transform SpawnPoint;

    private void OnTriggerEnter(Collider other) {
        if (other.name == "PlayerPC(Clone)") {
            other.gameObject.GetComponent<CharacterController>().enabled = false;
            other.transform.position = SpawnPoint.position;
            other.gameObject.GetComponent<CharacterController>().enabled = true;
        }
    }
}
