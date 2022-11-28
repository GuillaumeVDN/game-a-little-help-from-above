using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLocker : MonoBehaviour {

    [Header("Hand")]
    [SerializeField] private string PathWristRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    [SerializeField] private string PathWristLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";
    [SerializeField] private GameObject LockedHandPrefab;
    [SerializeField] private bool IsRight;

    [Header("Input")]
    [SerializeField] private SteamVR_Action_Boolean LockInput;

    public GameObject LockedHand { get; private set; } = null;
    public bool IsAllowed { get; set; } = true;
    private int _layerPlayerVR;
    private int _layerIntangible;

    void Start() {
        _layerPlayerVR = LayerMask.NameToLayer("PlayerVR");
        _layerIntangible = LayerMask.NameToLayer("Intangible");
    }

    void Update() {
        if (LockInput.stateDown) {
            if (IsAllowed) {
                // create locked hand at wrist position
                var wrist = transform.Find(IsRight ? PathWristRight : PathWristLeft);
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
        var layer = enabled ? _layerPlayerVR : _layerIntangible;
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
