using UnityEngine;

public class CheckpointTeleporter : MonoBehaviour {

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            _checkpointManager.ResetCheckpoint(true, false);
        }
    }

}
