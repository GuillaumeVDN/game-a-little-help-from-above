using System.Collections;
using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;

public class VRHandLocker : MonoBehaviour {

    [Header("Hand")]
    [SerializeField] private GameObject LockedHandPrefab;
    [SerializeField] private bool IsRight;

    [Header("Lock Fail")]
    [SerializeField] private Material LockFailMaterial;
    [SerializeField] private float ColorChangeTime = 5f;
    [SerializeField] private Renderer HandRenderer;
    [SerializeField] private Material OriginalMaterial;

    [Header("Input")]
    [SerializeField] private SteamVR_Action_Boolean LockInput;

    //Paths
    private string PathWristRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/Root/wrist_r";
    private string PathWristLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/Root/wrist_r";
    private string PathRendererRight = "RightRenderModel Slim(Clone)/vr_glove_right_model_slim(Clone)/slim_r/vr_glove_right_slim";
    private string PathRendererLeft = "LeftRenderModel Slim(Clone)/vr_glove_left_model_slim(Clone)/slim_l/vr_glove_right_slim";

    public GameObject LockedHand { get; private set; } = null;
    public bool IsAllowed { get; set; } = true;
    private Renderer _renderer;

    private float _currentChangeTime = 0f;
    private bool _animatingFail = false;
    private float _handDisappearLength;

    void Update() {
        // trying to lock hand
        if (LockInput.stateDown && LockedHand == null) {
            if (IsAllowed) {
                // create locked hand at wrist position
                var wrist = transform.Find(IsRight ? PathWristRight : PathWristLeft);
                LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);
                return;
            }
            if (!_animatingFail) {
                StartCoroutine(HandLockFailColorChange());
            }
        }
        // trying to lock down but still animating the unlocking
        else if (LockInput.stateDown && LockedHand != null && !_animatingFail) {
            StartCoroutine(HandLockFailColorChange());
        }
        // trying to unlock
        else if (LockInput.stateUp) {
            if (LockedHand != null) {
                LockedHand.GetComponent<Animator>().Play("LockedHandDisappear");
                _handDisappearLength = LockedHand.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).length;  // get animation length to wait for it to finish
                StartCoroutine(HandLockDisappear());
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

    private IEnumerator HandLockDisappear() {
        yield return new WaitForSecondsRealtime(_handDisappearLength);  // wait until finish

        // destroy object
        Destroy(LockedHand);
        LockedHand = null;
    }

}
