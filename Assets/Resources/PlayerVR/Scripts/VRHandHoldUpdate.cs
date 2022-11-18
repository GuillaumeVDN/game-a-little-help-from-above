using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class VRHandHoldUpdate : MonoBehaviour {

    public Hand Hand;

    private GameObject HeldObject;
    private int LayerIntangible;
    private int ObjectLayer;

    void Start() {
        LayerIntangible = LayerMask.NameToLayer("Intangible");
    }

    // Update is called once per frame
    void Update() {
        if (Hand.currentAttachedObject != null && HeldObject == null) {
            HeldObject = Hand.currentAttachedObject;
            ObjectLayer = HeldObject.layer;
            HeldObject.layer = LayerIntangible;
            Debug.Log("object grabbed");
        }
        if (Hand.IsGrabEnding(HeldObject)) {
            HeldObject.layer = ObjectLayer;
            HeldObject = null;
            Debug.Log("object let go");
        }

    }
}