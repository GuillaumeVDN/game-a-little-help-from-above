using UnityEngine;

public class LockedHandPCColliderReset : MonoBehaviour {

    private VRHandLocker LockerLeft;
    private VRHandLocker LockerRight;

    void Start() {
        LockerLeft = GameObject.Find("LeftHand").GetComponent<VRHandLocker>();
        LockerRight = GameObject.Find("RightHand").GetComponent<VRHandLocker>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            LockerLeft.IsAllowed = true;
            LockerRight.IsAllowed = true;
        }
    }

}
