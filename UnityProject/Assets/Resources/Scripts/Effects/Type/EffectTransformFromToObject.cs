using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EffectTransformFromToObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private float Speed = 0.5f;
    [SerializeField] private LayerMask PauseIfCollideMask;
    [SerializeField] private bool FixPlayerPCToGroundY;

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
    
    [Header("Visuals")]
    [SerializeField] private SoundToPlay SoundToPlayStart;
    [SerializeField] private SoundToPlay SoundToPlayEnd;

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
        float step = 0f;
        if (TransformPosition) {
            target = (endPos - startPos).magnitude;
            step = ((endPos - startPos).normalized * Speed).magnitude;
        } else if (TransformRotation) {
            target = 1f;
            step = Speed;
        }
        step = Mathf.Clamp(step, 0f, target);

        // visuals
        var outline = TargetObject.GetComponent<Outline>();
        if (outline)
            outline.enabled = true;
        SoundToPlayStart?.Play(TargetObject);
        
        // move
        for (float curr = 0f; curr < target;) {
            if (!IsColliding()) {
                float stepTime = step * Time.deltaTime;

                // move once to current step
                var prevPos = TargetObject.position;
                float t = curr / target;
                if (TransformPosition) TargetObject.localPosition = Vector3.Lerp(startPos, endPos, t);
                if (TransformRotation) TargetObject.localRotation = Quaternion.Lerp(startRot, endRot, t);

                var offy = prevPos.y - TargetObject.position.y;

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
                
                // re-save checkpoint data
                TargetObject.GetComponent<ObjectCheckpointData>()?.SavePositionAndRotation();
                
                // stop grabbing object
                DetachObjectFromPlayers(TargetObject.gameObject);
        
                // visuals
                if (FixPlayerPCToGroundY)
                    FixPCToGroundFor(TargetObject);
            }
            yield return null;
        }
        
        // visuals
        if (FixPlayerPCToGroundY)
            FixPCToGroundFor(TargetObject);
        if (outline)
            outline.enabled = false;
        SoundToPlayEnd?.Play(TargetObject);

        // force end position and rotation
        if (TransformPosition) TargetObject.localPosition = endPos;
        if (TransformRotation) TargetObject.localRotation = endRot;
        
        // re-save checkpoint data
        TargetObject.GetComponent<ObjectCheckpointData>()?.SavePositionAndRotation();
        
        // stop grabbing object
        DetachObjectFromPlayers(TargetObject.gameObject);

        // finish
        _running = false;
        callback?.Invoke(Result.Empty);
    }

    public override void CancelActive() {
        if (!_running) return;
        _running = false;

        if (TargetObject.GetComponent<Outline>() is {} o && o)
            o.enabled = false;

        StopAllCoroutines();
    }

    private bool IsColliding() {
        if (PauseIfCollideMask == 0) {
            return false;
        }
        foreach (var collider in _targetObjectColliders) {
            if (collider is BoxCollider box) {
                var overlap = Physics.OverlapBox(box.transform.position, box.bounds.extents, box.transform.rotation, PauseIfCollideMask);
                if (overlap.Length != 0 && overlap[0].gameObject != TargetObject.gameObject) {
                    return true;
                }
            }
            // TODO : other colliders
        }
        return false;
    }

}
