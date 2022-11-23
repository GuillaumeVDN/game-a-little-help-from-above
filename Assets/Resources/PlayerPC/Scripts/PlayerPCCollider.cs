using UnityEngine;

public class PlayerPCCollider : MonoBehaviour {

    /*private VRHandLocker LockerLeft;
    private VRHandLocker LockerRight;

    void Start() {
        LockerLeft = GameObject.Find("LeftHand").GetComponent<VRHandLocker>();
        LockerRight = GameObject.Find("RightHand").GetComponent<VRHandLocker>();
    }

    void OnControllerColliderHit(ControllerColliderHit hit) {
        // hand lock limiter
        if (hit.gameObject.name.Contains("LockedHandRight")) {
            LockerRight.IsAllowed = false;
        } else if (hit.gameObject.name.Contains("LockedHandLeft")) {
            LockerLeft.IsAllowed = false;
        } else if (hit.gameObject.GetComponent<LockedHandPCColliderReset>() != null) {
            LockerLeft.IsAllowed = true;
            LockerRight.IsAllowed = true;
        }

        // level exit
        if (hit.gameObject.GetComponent<Exiter>() != null) {
            Debug.Log(">>>>>>>>>> Wouhouuuu! <<<<<<<<<<");
        }
    }*/

}
