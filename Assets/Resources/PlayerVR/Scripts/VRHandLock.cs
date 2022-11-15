using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Valve.VR;

public class VRHandLock : MonoBehaviour {

    public GameObject LockedHand = null;
    public SteamVR_Action_Boolean LockInput;

    public GameObject LockedHandPrefab;
    public bool IsRight;

    public GameObject HandColliderPrefab;

    private Transform Wrist;
    private int IntangibleLayer;
    private int PinkLayer;

    void Start() {
        IntangibleLayer = LayerMask.NameToLayer("Intangible");
        PinkLayer = LayerMask.NameToLayer("Pink");
    }

    void Update() {
        if(LockInput.stateDown || Input.GetKeyDown("m")) {
            //get wrist
            if (IsRight) {
                Wrist = transform.Find("RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r");
            } else {
                Wrist = transform.Find("LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r");
            }
            
            
            //create locked hand at coords
            LockedHand = Instantiate(LockedHandPrefab, Wrist.position, Wrist.rotation);

            //change hand layer (and all children :) )

            SetLayer(IntangibleLayer, transform);
            SetLayer(IntangibleLayer, HandColliderPrefab.transform);
            //HandColliderPrefab.layer = IntangibleLayer;
        } else if(LockInput.stateUp || Input.GetKeyUp("m")) {
            //delete locked hand

            //destroy locked hand
            Destroy(LockedHand);
            LockedHand = null;

            //change hand layer
            SetLayer(PinkLayer, transform);
            //HandColliderPrefab.layer = PinkLayer;
            SetLayer(PinkLayer, HandColliderPrefab.transform);
        }
    }

    void SetLayer(int newLayer, Transform trans) {
        trans.gameObject.layer = newLayer;
        foreach (Transform child in trans) {
            child.gameObject.layer = newLayer;
            if (child.childCount > 0) {
                SetLayer(newLayer, child.transform);
            }
        }
    }
}
