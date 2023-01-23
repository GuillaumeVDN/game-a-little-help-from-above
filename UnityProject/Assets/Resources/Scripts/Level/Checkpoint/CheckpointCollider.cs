using UnityEngine;

public class CheckpointCollider : MonoBehaviour {

    [SerializeField] private Checkpoint Checkpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            _checkpointManager.SetCurrentCheckpoint(Checkpoint);
        }
    }

}
