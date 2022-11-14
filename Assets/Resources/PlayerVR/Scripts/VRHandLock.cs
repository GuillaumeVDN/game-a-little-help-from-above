using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Valve.VR;

public class VRHandLock : MonoBehaviour {

    public GameObject LockedHand = null;
    public SteamVR_Action_Boolean LockInput;

    public GameObject LockedHandPrefab;

    void Update() {
        if(LockInput.stateDown) {
            //create locked hand at coords
            LockedHand = Instantiate(LockedHandPrefab, transform.position, transform.rotation);
        } else if(LockInput.stateUp) {
            //delete locked hand
            Destroy(LockedHand);
            LockedHand = null;
        }
    }
}
