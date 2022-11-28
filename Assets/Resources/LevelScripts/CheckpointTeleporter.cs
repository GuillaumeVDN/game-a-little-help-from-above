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
        var point = CheckpointManager.CurrentCheckpoint.Point.transform;
        var rot = point.rotation;

        player.transform.SetPositionAndRotation(point.position, rot);

        player.transform.Find("ModelPlayerPC").transform.rotation = rot;
        player.GetComponent<PlayerPCCamera>().CameraYaw = rot.eulerAngles.y;
    }

}
