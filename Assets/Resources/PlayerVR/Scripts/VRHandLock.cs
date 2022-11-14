using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Valve.VR;

public class VRHandLock : MonoBehaviour {

    public GameObject LockedHand = null;
    public SteamVR_Action_Boolean LockInput;

    public GameObject LockedHandPrefab;

    void Update() {
        if(LockInput.stateDown || Input.GetKeyDown("m")) {
            //create locked hand at coords
            Debug.Log("Trigger pressed");
            LockedHand = Instantiate(LockedHandPrefab, transform.position, transform.rotation);
        } else if(LockInput.stateUp || Input.GetKeyUp("m")) {
            //delete locked hand
            Debug.Log("Trigger released");
            Destroy(LockedHand);
            LockedHand = null;
        }
    }
}
