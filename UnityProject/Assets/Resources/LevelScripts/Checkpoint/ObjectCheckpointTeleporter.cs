using UnityEngine;

public class ObjectCheckpointTeleporter : MonoBehaviour {

    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.GetComponent<ObjectCheckpointData>() is var data) {
            data.ResetPositionAndRotation();
        }
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject.GetComponent<ObjectCheckpointData>() is var data) {
            data.ResetPositionAndRotation();
        }
    }

}
