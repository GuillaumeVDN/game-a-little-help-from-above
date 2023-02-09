using System.Collections;
using UnityEngine;

public class EffectTransformFromToObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private float Speed = 0.5f;
    [SerializeField] private LayerMask PauseIfCollideMask;

    [Header("Position")]
    [SerializeField] private bool TransformPosition;
    [SerializeField] private bool UseObjectStartPosition;
    [SerializeField] private Vector3 LocalPositionStart;
    [SerializeField] private Vector3 LocalPositionEnd;

    [Header("Rotation")]
    [SerializeField] private bool TransformRotation;
    [SerializeField] private bool UseObjectStartRotation;
    [SerializeField] private Vector3 LocalRotationStart;
    [SerializeField] private Vector3 LocalRotationEnd;

    private bool _running = false;
    private Collider[] _targetObjectColliders;

    public override void Apply(DoneCallback callback = null) {
        if (_running) return;
        _running = true;
        _targetObjectColliders = TargetObject.GetComponentsInChildren<Collider>();

        StartCoroutine(Run(callback));
    }

    private IEnumerator Run(DoneCallback callback = null) {

        // figure out what to move
        var startPos = !UseObjectStartPosition ? LocalPositionStart : TargetObject.localPosition;
        var endPos = LocalPositionEnd;

        var startRot = TransformRotation && !UseObjectStartRotation ? Quaternion.Euler(LocalRotationStart.x, LocalRotationStart.y, LocalRotationStart.z) : TargetObject.localRotation;
        var endRot = TransformRotation ? Quaternion.Euler(LocalRotationEnd.x, LocalRotationEnd.y, LocalRotationEnd.z) : TargetObject.localRotation;

        // calculate step
        float target = 0f;
        var step = 0f;
        if (TransformPosition) {
            target = (endPos - startPos).magnitude;
            step = ((endPos - startPos).normalized * Speed).magnitude;
        } else if (TransformRotation) {
            target = 1f;
            step = Speed;
        }
        step = Mathf.Clamp(step, 0f, target);

        // highlight object
        Outline objectOutline = TargetObject.GetComponent<Outline>();
        if (objectOutline) objectOutline.enabled = true; 
        
        // move
        for (var curr = 0f; curr < target;) {
            if (!IsColliding()) {
                var stepTime = step * Time.deltaTime;

                // move once to current step
                var t = curr / target;
                if (TransformPosition) TargetObject.localPosition = Vector3.Lerp(startPos, endPos, t);
                if (TransformRotation) TargetObject.localRotation = Quaternion.Lerp(startRot, endRot, t);

                // if colliding now, rollback and don't increment step (this avoids being stuck in collider)
                if (IsColliding()) {
                    if (curr > 0f) {
                        t = (curr - stepTime) / target;
                        if (TransformPosition) TargetObject.localPosition = Vector3.Lerp(startPos, endPos, t);
                        if (TransformRotation) TargetObject.localRotation = Quaternion.Lerp(startRot, endRot, t);
                    }
                } else {
                    curr += stepTime;
                }
            }
            yield return null;
        }
        
        // stop highlight
        if (objectOutline) objectOutline.enabled = false;

        // force end position and rotation
        if (TransformPosition) TargetObject.localPosition = endPos;
        if (TransformRotation) TargetObject.localRotation = endRot;

        // finish
        _running = false;
        callback?.Invoke(Result.Empty);
    }

    public override void CancelActive() {
        if (!_running) return;
        _running = false;
        
        // stop highlight
        Outline objectOutline = TargetObject.GetComponent<Outline>();
        if (objectOutline) objectOutline.enabled = false;

        StopAllCoroutines();
    }

    private bool IsColliding() {
        if (PauseIfCollideMask == 0) {
            return false;
        }
        foreach (var collider in _targetObjectColliders) {
            if (collider is BoxCollider) {
                var box = collider as BoxCollider;
                var overlap = Physics.OverlapBox(box.transform.position, box.bounds.extents, box.transform.rotation, PauseIfCollideMask);
                if (overlap.Length != 0 && overlap[0].gameObject != TargetObject) {
                    return true;
                }
            }
            // TODO : other colliders
        }
        return false;
    }

}
