using UnityEngine;

public class ObjectCheckpointTeleporter : MonoBehaviour {

    void OnCollisionEnter(Collision collision) {
        var data = collision.gameObject.GetComponent<ObjectCheckpointData>();
        data?.ResetPositionAndRotation();
    }

    void OnTriggerEnter(Collider other) {
        var data = other.gameObject.GetComponent<ObjectCheckpointData>();
        data?.ResetPositionAndRotation();
    }

}
