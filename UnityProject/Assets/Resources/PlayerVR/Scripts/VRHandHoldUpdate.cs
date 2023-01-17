using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRHandHoldUpdate : MonoBehaviour {

    [SerializeField] private Hand Hand;

    private GameObject _heldObject;
    private int _layerIntangible;
    private int _objectLayer;

    void Start() {
        _layerIntangible = LayerMask.NameToLayer("Intangible");
    }

    // Update is called once per frame
    void Update() {
        if (Hand.currentAttachedObject != null && _heldObject == null) {
            _heldObject = Hand.currentAttachedObject;
            _objectLayer = _heldObject.layer;
            _heldObject.layer = _layerIntangible;
        }
        if (Hand.IsGrabEnding(_heldObject)) {
            _heldObject.layer = _objectLayer;
            _heldObject = null;
        }

    }
}