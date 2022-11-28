using UnityEngine;

public class VRHandCollisionSphere : MonoBehaviour {

    private VRHandCollisionListener _listener;

    void Start() {
        _listener = gameObject.GetComponentInParent<VRHandCollisionListener>();
    }

    void OnCollisionEnter(Collision collision) {
        _listener.OnSphereCollisionEnter(gameObject, collision.gameObject);
    }

    void OnCollisionExit(Collision collision) {
        _listener.OnSphereCollisionExit(gameObject, collision.gameObject);
    }

}
