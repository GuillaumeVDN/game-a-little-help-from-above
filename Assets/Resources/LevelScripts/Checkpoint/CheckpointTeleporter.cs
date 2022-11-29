using UnityEngine;

public class CheckpointTeleporter : MonoBehaviour {

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            _checkpointManager.ResetCheckpoint(true, false);
        }
    }

}
