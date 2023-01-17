using UnityEngine;

public class LockedHandPCColliderReset : MonoBehaviour {

    private VRHandLocker _lockerLeft;
    private VRHandLocker _lockerRight;

    void Start() {
        _lockerLeft = GameObject.Find("LeftHand")?.GetComponent<VRHandLocker>();
        _lockerRight = GameObject.Find("RightHand")?.GetComponent<VRHandLocker>();
    }

    void OnCollisionEnter(Collision collision) {
        if (_lockerLeft && _lockerRight) {  // null when testing without VR
            if (collision.collider.gameObject.name == "PlayerPC") {
                _lockerLeft.IsAllowed = true;
                _lockerRight.IsAllowed = true;
            }
        }
    }

}
