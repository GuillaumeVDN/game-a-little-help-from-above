using UnityEngine;

public class LockedHandCollider : MonoBehaviour {

    [SerializeField] private bool IsRight;

    private VRHandLocker _locker;

    void Start() {
        _locker = GameObject.Find((IsRight ? "Right" : "Left") + "Hand")?.GetComponent<VRHandLocker>();
    }

    void OnCollisionEnter(Collision collision) {
        if (_locker) {  // null when testing without VR
            if (collision.collider.gameObject.name == "PlayerPC") {
                _locker.IsAllowed = false;
            }
        }
    }

}
