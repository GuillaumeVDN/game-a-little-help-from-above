using UnityEngine;

public class CheckpointTeleporter : MonoBehaviour {

    private CheckpointManager CheckpointManager;

    void Start() {
        CheckpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            RespawnPlayer(other.gameObject);
        }
    }

    public void RespawnPlayer(GameObject player) {
        var controller = player.GetComponent<CharacterController>();

        controller.enabled = false;
        player.transform.position = CheckpointManager.CurrentCheckpoint.Point.transform.position;
        //player.transform.rotation = CheckpointManager.CurrentCheckpoint.Point.transform.rotation;
        controller.enabled = true;
    }

}
