using UnityEngine;

public class ObjectCheckpointData : MonoBehaviour {

    public Vector3 InitialPosition { get; private set; }
    public Quaternion InitialRotation { get; private set; }
    
    void Start() {
        InitialPosition = transform.position;
        InitialRotation = transform.rotation;
    }

}
