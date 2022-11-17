using UnityEngine;

public class VRHandCollisionSphere : MonoBehaviour {

    private VRHandCollisionListener Listener;

    void Start() {
        Listener = gameObject.GetComponentInParent<VRHandCollisionListener>();
    }

    void OnCollisionEnter(Collision collision) {
        Listener.OnSphereCollisionEnter(gameObject, collision.gameObject);
    }

    void OnCollisionExit(Collision collision) {
        Listener.OnSphereCollisionExit(gameObject, collision.gameObject);
    }

}
