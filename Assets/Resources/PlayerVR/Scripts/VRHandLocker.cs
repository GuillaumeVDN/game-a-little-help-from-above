using System.Collections;
using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLocker : MonoBehaviour {

    [Header("Hand")]
    [SerializeField] private string PathWristRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    [SerializeField] private string PathWristLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";
    [SerializeField] private string PathRendererRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/vr_glove_right_slim";
    [SerializeField] private string PathRendererLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/vr_glove_left_slim";
    [SerializeField] private GameObject LockedHandPrefab;
    [SerializeField] private bool IsRight;

    [Header("Lock Fail")]
    [SerializeField] private Material LockFailMaterial;
    [SerializeField] private float ColorChangeTime = 5f;
    [SerializeField] private Renderer HandRenderer;
    [SerializeField] private Material OriginalMaterial;

    [Header("Input")]
    [SerializeField] private SteamVR_Action_Boolean LockInput;

    public GameObject LockedHand { get; private set; } = null;
    public bool IsAllowed { get; set; } = true;
    private int _layerPlayerVR;
    private int _layerIntangible;
    private Renderer _renderer;

    private float _currentChangeTime = 0f;
    private bool _animatingFail = false;
    private float _handDisappearLength;

    void Start() {
        _layerPlayerVR = LayerMask.NameToLayer("PlayerVR");
        _layerIntangible = LayerMask.NameToLayer("Intangible");
    }

    void Update() {
        if (LockInput.stateDown && LockedHand == null) {
            if (IsAllowed) {
                // create locked hand at wrist position
                var wrist = transform.Find(IsRight ? PathWristRight : PathWristLeft);
                LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);

                //LockedHand.GetComponent<Animator>().Play("LockedHandAppear");

                // disable hand collider while locked hand exists
                SetHandColliderEnabled(false);
            } else if(!_animatingFail) {
                StartCoroutine(HandLockFailColorChange());
            }
        } else if(LockInput.stateDown && LockedHand != null && !_animatingFail) {
            StartCoroutine(HandLockFailColorChange());
        } else if (LockInput.stateUp) {
            if(LockedHand != null) {
                // start disappearing animation
                LockedHand.GetComponent<Animator>().Play("LockedHandDisappear");

                //get animation length for waiting for it to finisg
                _handDisappearLength = LockedHand.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;

                StartCoroutine(HandLockDisappear());
            }
            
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

    private IEnumerator HandLockFailColorChange() {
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

    /*
    private IEnumerator HandLockAppear(GameObject lockedHand) {
        _lockedHandScale = 0f;
        while(_lockedHandScale < 1f) {
            lockedHand.transform.localScale = new Vector3(_lockedHandScale, _lockedHandScale, _lockedHandScale);
            _lockedHandScale += 1 / 60;
            yield return null;
        }
        Debug.Log("hand appeared");
    }*/

    private IEnumerator HandLockDisappear() {

        //wait until animation finish
        yield return new WaitForSecondsRealtime(_handDisappearLength);

        //destroy object
        Destroy(LockedHand);
        LockedHand = null;

        // enable hand collider again
        SetHandColliderEnabled(true);
    }
}
