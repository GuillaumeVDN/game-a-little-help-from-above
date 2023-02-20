using UnityEngine;

public class ObjectCheckpointData : MonoBehaviour {

    public Vector3 InitialPosition { get; private set; }
    public Quaternion InitialRotation { get; private set; }
    
    void Start() {
        SavePositionAndRotation();
    }

    public void SavePositionAndRotation() {
        InitialPosition = transform.position;
        InitialRotation = transform.rotation;
    }

    public void ResetPositionAndRotation() {
        transform.SetPositionAndRotation(InitialPosition, InitialRotation);
        var rb = GetComponent<Rigidbody>();
        if (rb) {
            rb.velocity = new();
        }
    }

}
