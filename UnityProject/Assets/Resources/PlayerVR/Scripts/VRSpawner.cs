using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRSpawner : MonoBehaviour {

    [SerializeField] private Transform SpawnPoint;
    [SerializeField] private GameObject PlayerVRPrefab;

    void Start() {
        
        // spawn playerVR if not there, else teleport him to spawn point
        if (GameObject.Find("PlayerVR") == null || GameObject.Find("VRCamera") == null) {
            GameObject playerVR = Instantiate(PlayerVRPrefab, SpawnPoint.position, Quaternion.identity);
            playerVR.name = "PlayerVR";
        } else {
            var playerVR = GameObject.Find("PlayerVR").transform;
            var camera = GameObject.Find("VRCamera").transform;

            // teleport player
            var cameraPos = camera.position;
            var playerPos = playerVR.position;
            var offsetCamPlayer = new Vector3(cameraPos.x - playerPos.x, 0, cameraPos.z - playerPos.z);
            var newRigPos = new Vector3(SpawnPoint.position.x - offsetCamPlayer.x, playerVR.position.y, SpawnPoint.position.z - offsetCamPlayer.z);
            playerVR.transform.position = newRigPos;

            // rotate 
            var player = Player.instance;
            var playerFeetOffset = player.trackingOriginTransform.position - player.feetPositionGuess;
            player.trackingOriginTransform.position -= playerFeetOffset;
            var angle = SpawnPoint.rotation.eulerAngles.y - camera.transform.rotation.eulerAngles.y;
            player.transform.Rotate(Vector3.up, angle);
            playerFeetOffset = Quaternion.Euler(0.0f, angle, 0.0f) * playerFeetOffset;
            player.trackingOriginTransform.position += playerFeetOffset;
        }
    }
}
