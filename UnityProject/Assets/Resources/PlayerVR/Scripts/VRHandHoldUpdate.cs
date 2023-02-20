using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRHandHoldUpdate : MonoBehaviour {

    [SerializeField] private Hand Hand;
    [SerializeField] private LayerMask LetGoLayerMask;

    public GameObject HeldObject { get; private set; }
    private int _layerIntangible;
    private int _objectLayer;

    void Start() {
        _layerIntangible = LayerMask.NameToLayer("Intangible");
    }

    void Update() {
        // make object intangible when it's grabbed
        if (Hand.currentAttachedObject != null && HeldObject == null) {
            HeldObject = Hand.currentAttachedObject;
            _objectLayer = HeldObject.layer;
            HeldObject.layer = _layerIntangible;
        }
        // force drop the object if it changed layer since grabbed
        else if (HeldObject != null && HeldObject.layer != _layerIntangible) {  // if object color/layer has changed during grab
            _objectLayer = HeldObject.layer;
            HeldObject.layer = _layerIntangible;
            if (LetGoLayerMask == (LetGoLayerMask | (1 << _objectLayer))) {
                DetachHeldObject();
            }
        }
        
        // reset original layer on natural drop
        if (Hand.IsGrabEnding(HeldObject)) {
            HeldObject.layer = _objectLayer;
            HeldObject = null;
        }
    }

    public void DetachHeldObject() {
        Hand.DetachObject(HeldObject);
        HeldObject.layer = _objectLayer; 
        HeldObject = null;
    }
    
}
