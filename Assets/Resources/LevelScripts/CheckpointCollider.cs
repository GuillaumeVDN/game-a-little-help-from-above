using UnityEngine;

public class CheckpointCollider : MonoBehaviour {

    public Checkpoint Checkpoint;

    private CheckpointManager CheckpointManager;

    void Start() {
        CheckpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC" && !Checkpoint.AlreadyActivated) {
            Checkpoint.AlreadyActivated = true;
            CheckpointManager.CurrentCheckpoint = Checkpoint;
        }
    }

}
