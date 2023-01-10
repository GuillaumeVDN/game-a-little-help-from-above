using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRSpawner : MonoBehaviour {

    void Start() {
        if (GameObject.Find("PlayerVR") == null) return;  // testing

        var spawn = GameObject.Find("VRSpawn").transform;
        var playerVR = GameObject.Find("PlayerVR").transform;
        var camera = GameObject.Find("VRCamera").transform;

        // teleport player
        var cameraPos = camera.position;
        var playerPos = playerVR.position;
        var offsetCamPlayer = new Vector3(cameraPos.x - playerPos.x, 0, cameraPos.z - playerPos.z);
        var newRigPos = new Vector3(spawn.position.x - offsetCamPlayer.x, playerVR.position.y, spawn.position.z - offsetCamPlayer.z);
        playerVR.transform.position = newRigPos;

        // rotate 
        var player = Player.instance;
        var playerFeetOffset = player.trackingOriginTransform.position - player.feetPositionGuess;
        player.trackingOriginTransform.position -= playerFeetOffset;
        var angle = spawn.rotation.eulerAngles.y - camera.transform.rotation.eulerAngles.y;
        player.transform.Rotate(Vector3.up, angle);
        playerFeetOffset = Quaternion.Euler(0.0f, angle, 0.0f) * playerFeetOffset;
        player.trackingOriginTransform.position += playerFeetOffset;
    }

}
