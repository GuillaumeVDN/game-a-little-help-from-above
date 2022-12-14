using System.Collections;
using System.Linq;
using UnityEngine;

public class EffectTransformFromToObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private float Speed = 0.01f;
    [SerializeField] private LayerMask PauseIfCollideMask;

    [Header("Position")]
    [SerializeField] private bool TransformPosition;
    [SerializeField] private bool UseObjectStartPosition;
    [SerializeField] private Vector3 LocalPositionStart;
    [SerializeField] private Vector3 LocalPositionEnd;

    [Header("Rotation")]
    [SerializeField] private bool TransformRotation;
    [SerializeField] private bool UseObjectStartRotation;
    [SerializeField] private Vector3 RotationStart;
    [SerializeField] private Vector3 RotationEnd;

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
        var startPos = TransformPosition && !UseObjectStartPosition ? TargetObject.parent.TransformPoint(LocalPositionStart) : TargetObject.position;
        var endPos = TransformPosition ? TargetObject.parent.TransformPoint(LocalPositionEnd) : TargetObject.position;

        var startRot = TransformRotation && !UseObjectStartRotation ? Quaternion.Euler(RotationStart.x, RotationStart.y, RotationStart.z) : TargetObject.rotation;
        var endRot = TransformRotation ? Quaternion.Euler(RotationEnd.x, RotationEnd.y, RotationEnd.z) : TargetObject.rotation;

        // calculate step
        float target = 0f;
        var step = 0f;
        if (TransformPosition) {
            target = (endPos - startPos).magnitude;
            step = ((endPos - startPos).normalized * Speed).magnitude;
        } else if (TransformRotation) {
            var diff = startRot * Quaternion.Inverse(endRot);
            target = TargetRot(diff.eulerAngles.x) + TargetRot(diff.eulerAngles.y) + TargetRot(diff.eulerAngles.z);
            step = 360f * 3f * Speed;
        }
        step = Mathf.Clamp(step, 0f, target);

        // move
        for (var curr = 0f; curr < target;) {
            if (!CheckColliding()) {
                // move once to current step
                var t = curr / target;
                if (TransformPosition) TargetObject.position = Vector3.Lerp(startPos, endPos, t);
                if (TransformRotation) TargetObject.rotation = Quaternion.Lerp(startRot, endRot, t);

                // if colliding now, rollback and don't increment step (this avoids being stuck in collider)
                if (CheckColliding()) {
                    if (curr > 0f) {
                        t = (curr - step) / target;
                        if (TransformPosition) TargetObject.position = Vector3.Lerp(startPos, endPos, t);
                        if (TransformRotation) TargetObject.rotation = Quaternion.Lerp(startRot, endRot, t);
                    }
                } else {
                    curr += step;
                }
            }
            yield return null;
        }

        // force end position and rotation
        if (TransformPosition) TargetObject.position = endPos;
        if (TransformRotation) TargetObject.rotation = endRot;

        // finish
        _running = false;
        callback?.Invoke(Result.Empty);
    }

    public override void CancelActive() {
        if (!_running) return;
        _running = false;

        StopAllCoroutines();
    }

    private bool CheckColliding() {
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

    private static float TargetRot(float angle) {
        return Mathf.Abs(angle > 180 ? angle - 180 : angle);
    }

}
