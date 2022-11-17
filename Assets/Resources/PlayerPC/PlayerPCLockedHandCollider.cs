using UnityEngine;

public class PlayerPCLockedHandCollider : MonoBehaviour {

    private VRHandLocker Locker;

    void Start() {
        Locker = gameObject.GetComponent<VRHandLocker>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit) {
        Debug.Log("player collider hit " + hit.gameObject.name);
        if (hit.gameObject.name.Contains("HandCollider")) {
            Locker.IsAllowed = false;
        } else if (hit.gameObject.GetComponent<PlayerPCLockedHandColliderReset>() != null) {
            Locker.IsAllowed = true;
        }
    }

}