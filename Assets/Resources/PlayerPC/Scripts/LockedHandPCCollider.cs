using UnityEngine;

public class LockedHandPCCollider : MonoBehaviour {

    private VRHandLocker LockerLeft;
    private VRHandLocker LockerRight;

    void Start() {
        LockerLeft = GameObject.Find("LeftHand")?.GetComponent<VRHandLocker>();
        LockerRight = GameObject.Find("RightHand")?.GetComponent<VRHandLocker>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit) {
        if (LockerLeft == null || LockerRight == null) return;  // debug without VR
        Debug.Log("player collider hit " + hit.gameObject.name);

        if (hit.gameObject.name.Contains("HandCollider")) {
            LockerLeft.IsAllowed = false;
            LockerRight.IsAllowed = false;
        }
        else if (hit.gameObject.GetComponent<LockedHandPCColliderReset>() != null) {
            LockerLeft.IsAllowed = true;
            LockerRight.IsAllowed = true;
        }
    }

}
