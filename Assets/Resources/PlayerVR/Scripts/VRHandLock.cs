using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLock : MonoBehaviour {

    private const string PATH_WRIST_RIGHT = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    private const string PATH_WRIST_LEFT = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";

    public GameObject LockedHandPrefab;
    public SteamVR_Action_Boolean LockInput;
    public bool IsRight;

    public GameObject LockedHand { get; private set; } = null;
    private HandCollider _handCollider;

    void Start() {
        _handCollider = gameObject.GetComponent<HandPhysics>().handCollider;
    }

    void Update() {
        if (LockInput.stateDown) {
            if (_handCollider.CollidingObjects.Count > 0) {
                return;  // TODO : notify player with sound and color change or something
            }

            // create locked hand at wrist position
            var wrist = transform.Find(IsRight ? PATH_WRIST_RIGHT : PATH_WRIST_LEFT);
            LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);

            // disable hand collider while locked hand exists
            SetHandColliderEnabled(false);
            
        } else if (LockInput.stateUp) {
            // destroy locked hand
            Destroy(LockedHand);
            LockedHand = null;

            // enable hand collider again
            SetHandColliderEnabled(true);
        }
    }

    private void SetHandColliderEnabled(bool enabled) {
        _handCollider.SetCollisionDetectionEnabled(false);

        /* TODO : si ceci ne marche pas, essayer de mettre le layer à chaque collider de "collider" (array de collider + fingerscollider)
            LayerMask.NameToLayer("Intangible" ou "Pink")
            https://forum.unity.com/threads/how-to-stop-steamvr-hand-objects-physically-colliding-with-objects-with-colliders.825108/
            https://docs.unity3d.com/ScriptReference/Physics.IgnoreCollision.html
            https://www.reddit.com/r/learnVRdev/comments/ja13k8/unity_steamvr_player_rig_issue/
        */
    }

}
