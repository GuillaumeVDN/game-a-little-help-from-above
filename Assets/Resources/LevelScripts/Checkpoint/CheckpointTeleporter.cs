using UnityEngine;

public class CheckpointTeleporter : MonoBehaviour {

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            _checkpointManager.ResetCheckpoint(CheckpointType.PLATFORM);
        }
    }

}
