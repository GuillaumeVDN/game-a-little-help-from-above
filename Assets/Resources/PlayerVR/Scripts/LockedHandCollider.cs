using UnityEngine;

public class LockedHandCollider : MonoBehaviour {

    public bool IsRight;

    private VRHandLocker Locker;

    void Start() {
        Locker = GameObject.Find((IsRight ? "Right" : "Left") + "Hand").GetComponent<VRHandLocker>();
    }

    void OnCollisionEnter(Collision collision) {
        if (collision.collider.gameObject.name == "PlayerPC") {
            Locker.IsAllowed = false;
        }
    }

}
