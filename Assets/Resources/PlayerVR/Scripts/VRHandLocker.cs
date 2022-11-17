using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLocker : MonoBehaviour {

    private const string PATH_WRIST_RIGHT = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    private const string PATH_WRIST_LEFT = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";

    public GameObject LockedHandPrefab;
    public SteamVR_Action_Boolean LockInput;
    public bool IsRight;

    public GameObject LockedHand { get; private set; } = null;
    public bool IsAllowed = true;

    void Update() {
        if (LockInput.stateDown) {
            if (IsAllowed) {
                // create locked hand at wrist position
                var wrist = transform.Find(IsRight ? PATH_WRIST_RIGHT : PATH_WRIST_LEFT);
                LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);

                // disable hand collider while locked hand exists
                SetHandColliderEnabled(false);
            }
        } else if (LockInput.stateUp) {
            // destroy locked hand
            Destroy(LockedHand);
            LockedHand = null;

            // enable hand collider again
            SetHandColliderEnabled(true);
        }
    }

    private void SetHandColliderEnabled(bool enabled) {
        var handCollider = gameObject.GetComponent<HandPhysics>().handCollider;
        var layer = enabled ? 11 : 6;  // TODO : LayerMask.NameToLayer(enabled ? "Pink" : "Intangible");
        SetLayerRec(layer, handCollider.transform);
    }
    
    private void SetLayerRec(int newLayer, Transform trans) {
        trans.gameObject.layer = newLayer;
        foreach (Transform child in trans) {
            child.gameObject.layer = newLayer;
            if (child.childCount > 0) {
                SetLayerRec(newLayer, child.transform);
            }
        }
    }

}
