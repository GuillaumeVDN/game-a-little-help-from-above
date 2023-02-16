using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRHandHoldUpdate : MonoBehaviour {

    [SerializeField] private Hand Hand;
    [SerializeField] private LayerMask LetGoLayerMask;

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
        } else if (_heldObject != null && _heldObject.layer != _layerIntangible) { //if object color/layer has changed during grab
            _objectLayer = _heldObject.layer;
            _heldObject.layer = _layerIntangible;
            if (LetGoLayerMask == (LetGoLayerMask | (1 << _objectLayer))) {
                Hand.DetachObject(_heldObject);
                _heldObject.layer = _objectLayer; 
                _heldObject = null;
            }
        }
        if (Hand.IsGrabEnding(_heldObject)) {
            _heldObject.layer = _objectLayer;
            _heldObject = null;
        }
    }
}