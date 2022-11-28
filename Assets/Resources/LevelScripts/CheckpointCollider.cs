using UnityEngine;

public class CheckpointCollider : MonoBehaviour {

    [SerializeField] private Checkpoint Checkpoint;

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC" && !Checkpoint.AlreadyActivated) {
            Checkpoint.AlreadyActivated = true;
            _checkpointManager.CurrentCheckpoint = Checkpoint;
        }
    }

}
