using UnityEngine;

public class CheckpointCollider : MonoBehaviour {

    [SerializeField] private Checkpoint Checkpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name == "PlayerPC") {
            _checkpointManager.SetCurrentCheckpoint(Checkpoint);
        }
    }

}
