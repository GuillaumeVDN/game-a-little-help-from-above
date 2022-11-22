using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnScript : MonoBehaviour
{
    public Transform SpawnPoint;

    public void RespawnPlayer(GameObject player) {
        player.GetComponent<CharacterController>().enabled = false;
        player.transform.position = SpawnPoint.position;
        player.gameObject.GetComponent<CharacterController>().enabled = true;
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            RespawnPlayer(collision.collider.gameObject);
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            RespawnPlayer(other.gameObject);
        }
    }
}
