using System.Collections;
using UnityEngine;

public class EffectTransformFromToObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private Vector3 LocalPositionStart;
    [SerializeField] private Vector3 LocalPositionEnd;
    [SerializeField] private Vector3 RotationStart;
    [SerializeField] private Vector3 RotationEnd;
    [SerializeField] private float Speed = 0.05f;

    private bool _running = false;

    public override void Apply(DoneCallback callback = null) {
        if (_running) return;
        _running = true;

        StartCoroutine(Run(callback));
    }

    private IEnumerator Run(DoneCallback callback = null) {

        // figure out what to move
        bool doPos = LocalPositionEnd != Vector3.zero;
        var startPos = doPos ? TargetObject.parent.TransformPoint(LocalPositionStart) : TargetObject.position;
        var endPos = doPos ? TargetObject.parent.TransformPoint(LocalPositionEnd) : TargetObject.position;

        bool doRot = RotationEnd != Vector3.zero;
        var startRot = doRot ? Quaternion.Euler(RotationStart.x, RotationStart.y, RotationStart.z) : TargetObject.rotation;
        var endRot = doRot ? Quaternion.Euler(RotationEnd.x, RotationEnd.y, RotationEnd.z) : TargetObject.rotation;

        // calculate step
        float target = 0f;
        var step = 0f;
        if (doPos) {
            target = (endPos - startPos).magnitude;
            step = ((endPos - startPos).normalized * Speed).magnitude;
        } else if (doRot) {
            var diff = startRot * Quaternion.Inverse(endRot);
            target = diff.eulerAngles.x + diff.eulerAngles.y + diff.eulerAngles.z;
            step = 360f * 3f * Speed;
        }
        step = Mathf.Clamp(step, 0f, target);

        // force start position and rotation
        TargetObject.SetPositionAndRotation(startPos, startRot);

        // move
        for (var curr = 0f; curr < target; curr += step) {
            var t = curr / target;
            TargetObject.SetPositionAndRotation(Vector3.Lerp(startPos, endPos, t), Quaternion.Lerp(startRot, endRot, t));
            yield return null;
        }

        // force end position and rotation
        TargetObject.SetPositionAndRotation(endPos, endRot);

        // finish
        _running = false;
        callback?.Invoke(Result.Empty);
    }

}
