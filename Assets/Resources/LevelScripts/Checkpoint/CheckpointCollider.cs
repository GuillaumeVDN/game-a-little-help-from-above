using UnityEngine;

public class CheckpointCollider : MonoBehaviour {

    [SerializeField] private Checkpoint Checkpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = FindObjectOfType<CheckpointManager>();
    }

    void OnTriggerEnter(Collider col) {
        if (col.gameObject.name == "PlayerPC" && !Checkpoint.AlreadyActivated) {
            Checkpoint.AlreadyActivated = true;
            _checkpointManager.CurrentCheckpoint = Checkpoint;
        }
    }

}
