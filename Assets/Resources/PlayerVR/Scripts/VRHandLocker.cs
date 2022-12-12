using System.Collections;
using System.Linq;
using UnityEngine;

using Valve.VR;
using Valve.VR.InteractionSystem;
using static UnityEditor.Experimental.GraphView.GraphView;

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

    [Header("Input")]
    [SerializeField] private SteamVR_Action_Boolean LockInput;

    //Paths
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

    void Update() {
        // trying to lock hand
        if (LockInput.stateDown && LockedHand == null) {
            if (IsAllowed && WristCanLockInCurrentArea()) {
                // create locked hand ; animation will start itself automatically
                var wrist = GetWrist();
                LockedHand = Instantiate(LockedHandPrefab, wrist.position, wrist.rotation);
            }
            else if (!_animatingFail) {  // couldn't lock, animate fail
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

    private Transform GetWrist() {
        return transform.Find(IsRight ? PathWristRight : PathWristLeft);
    }

    private bool WristCanLockInCurrentArea() {
        var collider = GameObject.Find(IsRight ? NameColliderRight : NameColliderLeft);
        var colliders = collider.GetComponentsInChildren<SphereCollider>();
        Debug.Log("Sphere colliders : " + colliders.Length);
        foreach (var coll in colliders) {
            var lossyScale = coll.transform.lossyScale;
            var scale = Mathf.Max(lossyScale.x, lossyScale.y, lossyScale.z);
            var center = coll.transform.TransformPoint(coll.center);
            var radius = scale * coll.radius;
            var overlapping = Physics.OverlapSphere(center, radius);
            Debug.Log("... checking " + coll.gameObject.name);
            Debug.Log("- center " + center);
            Debug.Log("- radius " + radius + " (scale " + scale + ")");
            if (overlapping.Any(coll => !CanLockInLayer(coll.gameObject.layer))) {
                return false;
            }
        }
        return true;

        /*var wrist = GetWrist();
        var colliders = LockedHandPrefab.GetComponentsInChildren<BoxCollider>();
        foreach (var collider in colliders) {
            Debug.Log(collider);
            var center = wrist.position + collider.transform.TransformPoint(collider.center);
            Debug.Log("center " + center);
            Debug.Log("wrist " + wrist.position);
            Debug.Log("bounds " + collider.bounds.extents);
            var overlapping = Physics.OverlapBox(center, new Vector3(), wrist.rotation);
            Debug.Log("overlapping " + overlapping.Length);
            if (overlapping.Any(coll => !CanLockInLayer(coll.gameObject.layer))) {
                return false;
            }
        }
        return true;*/
    }

    private bool CanLockInLayer(int layer) {
        return CantLockInMask != (CantLockInMask | (1 << layer));
    }

}
