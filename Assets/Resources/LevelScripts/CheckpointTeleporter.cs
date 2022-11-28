using UnityEngine;

public class CheckpointTeleporter : MonoBehaviour {

    private CheckpointManager _checkpointManager;

    void Start() {
        _checkpointManager = GameObject.Find("SpawnExit").GetComponent<CheckpointManager>();
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.name == "PlayerPC") {
            RespawnPlayer(other.gameObject);
        }
    }

    public void RespawnPlayer(GameObject player) {
        var point = _checkpointManager.CurrentCheckpoint.Point.transform;
        var rot = point.rotation;

        player.transform.SetPositionAndRotation(point.position, rot);
        player.GetComponent<PlayerPCCamera>().SetRotation(rot);
    }

}
