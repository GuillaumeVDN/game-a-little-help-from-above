using System;
using System.Collections;
using System.Linq;
using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLocker : MonoBehaviour {

    [Header("Hand")]
    [SerializeField] private GameObject LockedHandPrefab;
    [SerializeField] private bool IsRight;
    [SerializeField] private LayerMask CantLockInMask;

    [Header("Lock Fail")]
    [SerializeField] private Material LockFailMaterial;
    [SerializeField] private float ColorChangeTime = 5f;
    [SerializeField] private Renderer HandRenderer;
    [SerializeField] private Material OriginalMaterial;
    [SerializeField] private SoundToPlay LockFailSound;

    [Header("Locked Visual")]
    [SerializeField] private float FresnelBiasWhenCanLock = 1f;

    [Header("Input")]
    [SerializeField] private SteamVR_Action_Boolean LockInput;

    private string PathWristRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    private string PathWristLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";
    private string PathRendererRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/vr_glove_right_slim";
    private string PathRendererLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/vr_glove_right_slim";
    private string NameColliderRight = "HandColliderRight(Clone)";
    private string NameColliderLeft = "HandColliderLeft(Clone)";

    public GameObject LockedHand { get; private set; } = null;
    public bool IsAllowed { get; set; } = true;
    private Renderer _renderer;

    private float _currentChangeTime = 0f;
    private bool _animatingFail = false;
    private float _handDisappearLength;

    private float _disableHandCollisionsTime = 0.4f;
    
    //hints
    private Coroutine _hintCoroutine;

    private void Start() {
        Invoke("ShowLockHints", 5.0f);
    }

    void Update() {
        // check if can lock in current area
        bool canLockInArea = WristCanLockInCurrentArea();
        
        // trying to lock hand
        if (LockInput.stateDown && LockedHand == null) {
            if (canLockInArea) {
                if (IsAllowed) {
                    // create locked hand ; animation will start itself automatically
                    var wrist = GetWrist();
                    LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);
                    // deactivate colliders to avoid collisions when spawning
                    StartCoroutine(HandSpawnAvoidCollisions(LockedHand));
                    
                    // stop hints
                    if (_hintCoroutine != null) {
                        HideLockHints();
                    }
                }
                else if (!_animatingFail) {  // couldn't lock, animate fail
                    StartCoroutine(HandLockFailColorChange());
                }
            }
        }
        // trying to lock down but still animating the unlocking
        else if (LockInput.stateDown && LockedHand != null && !_animatingFail) {
            StartCoroutine(HandLockFailColorChange());
        }
        // trying to unlock
        else if (LockInput.stateUp) {
            if (LockedHand != null) {
                // deactivate colliders to avoid collisions when destroying hand
                foreach (BoxCollider box in LockedHand.GetComponents<BoxCollider>()) {
                    box.enabled = false;
                }
                LockedHand.GetComponent<Animator>().Play("LockedHandDisappear");
                _handDisappearLength = LockedHand.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;  // get animation length to wait for it to finish
                StartCoroutine(HandLockDisappear());
            }
        }
        
        // update hand visual depending on if can lock or not in area
        if (_renderer) {
            if (!canLockInArea) {
                HandCantLockVisual();
            } else {
                HandCanLockVisual();
            }
        } else {
            if (transform.Find(IsRight ? PathRendererRight : PathRendererLeft)) {
                _renderer = transform.Find(IsRight ? PathRendererRight : PathRendererLeft).GetComponentInChildren<Renderer>();
            }
        }
    }

    private IEnumerator HandSpawnAvoidCollisions(GameObject hand) {
        foreach(BoxCollider box in hand.GetComponents<BoxCollider>()) {
            box.enabled = false;
        }
        float time = 0;
        while(time < _disableHandCollisionsTime) {
            yield return null;
            time += Time.deltaTime;
        }
        if(hand != null) {
            foreach (BoxCollider box in hand.GetComponents<BoxCollider>()) {
                box.enabled = true;
            }
        }
    }

    private IEnumerator HandLockFailColorChange() {
        LockFailSound?.Play(transform);
        
        _animatingFail = true;
        _renderer = transform.Find(IsRight ? PathRendererRight : PathRendererLeft).GetComponentInChildren<Renderer>();
        while (_currentChangeTime < ColorChangeTime) {
            _currentChangeTime += Time.deltaTime;
            _renderer.material.Lerp(LockFailMaterial, OriginalMaterial, _currentChangeTime);
            yield return null;
        }
        _currentChangeTime = 0f;
        _animatingFail = false;
    }

    private IEnumerator HandLockDisappear() {
        yield return new WaitForSecondsRealtime(_handDisappearLength);  // wait until finish

        // destroy object
        Destroy(LockedHand);
        LockedHand = null;
    }

    private Transform GetWrist() {
        return transform.Find(IsRight ? PathWristRight : PathWristLeft);
    }

    private bool WristCanLockInCurrentArea() {
        var collider = GameObject.Find(IsRight ? NameColliderRight : NameColliderLeft);
        var colliders = collider.GetComponentsInChildren<SphereCollider>();
        foreach (var coll in colliders) {
            var lossyScale = coll.transform.lossyScale;
            var scale = Mathf.Max(lossyScale.x, lossyScale.y, lossyScale.z);
            var center = coll.transform.TransformPoint(coll.center);
            var radius = scale * coll.radius;
            var overlapping = Physics.OverlapSphere(center, radius);
            if (overlapping.Any(coll => !CanLockInLayer(coll.gameObject.layer))) {
                return false;
            }
        }
        return true;
    }

    private bool CanLockInLayer(int layer) {
        return CantLockInMask != (CantLockInMask | (1 << layer));
    }

    private void HandCantLockVisual() {
        _renderer.material = OriginalMaterial;
        _renderer.material.SetFloat("_FresnelBias", 0);
    }

    private void HandCanLockVisual() {
        _renderer.material.SetFloat("_FresnelBias", FresnelBiasWhenCanLock); 
    }

    private void ShowLockHints() {
        _hintCoroutine = StartCoroutine(LockHintCoroutine());
    }

    private void HideLockHints() {
        ControllerButtonHints.HideTextHint(GetComponent<Hand>(), LockInput);
        StopCoroutine(_hintCoroutine);
    }
    
    private IEnumerator LockHintCoroutine() {
        float prevBreakTime = Time.time;
        float prevHapticPulseTime = Time.time;

        Hand hand = GetComponent<Hand>();
        
        while ( true ) {
            bool pulsed = false;
            
            bool isShowingHint = !string.IsNullOrEmpty( ControllerButtonHints.GetActiveHintText( hand, LockInput) );
            if ( !isShowingHint ) {
                ControllerButtonHints.ShowTextHint( hand, LockInput, "Lock Hand" );
                prevBreakTime = Time.time;
                prevHapticPulseTime = Time.time;
            }

            if ( Time.time > prevHapticPulseTime + 0.05f ) {
                //Haptic pulse for a few seconds
                pulsed = true;

                hand.TriggerHapticPulse( 500 );
            }

            if ( Time.time > prevBreakTime + 3.0f ) { //Take a break for a few seconds
                yield return new WaitForSeconds( 3.0f );
                prevBreakTime = Time.time; 
            }

            if ( pulsed ) {
                prevHapticPulseTime = Time.time;
            }

            yield return null;
        }
    }
}
