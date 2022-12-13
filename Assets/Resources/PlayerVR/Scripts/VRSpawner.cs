using UnityEngine;

public class VRSpawner : MonoBehaviour {

    void Start() {
        var spawn = GameObject.Find("VRSpawn");
        var playerVR = GameObject.Find("PlayerVR");
        var camera = GameObject.Find("VRCamera");

        var cameraPos = camera.transform.position;
        var playerPos = playerVR.transform.position;
        var offsetCamPlayer = new Vector3(cameraPos.x - playerPos.x, 0, cameraPos.z - playerPos.z);
        var newRigPos = new Vector3(spawn.transform.position.x - offsetCamPlayer.x, playerVR.transform.position.y, spawn.transform.position.z - offsetCamPlayer.z);
        playerVR.transform.SetPositionAndRotation(newRigPos, spawn.transform.rotation);
        camera.transform.rotation = spawn.transform.rotation;
    }

}
