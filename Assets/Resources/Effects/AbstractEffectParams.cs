using System;
using UnityEngine;

public struct AbstractEffectParams {

    public static readonly AbstractEffectParams Empty = new AbstractEffectParams();

    public delegate void DoneCallback();

    public readonly Vector3? TargetPosition;
    public readonly Quaternion? TargetRotation;
    public readonly GameObject TargetObject;
    public readonly GameObject TargetPrefab;
    public readonly Material TargetMaterial;
    public readonly int? TargetLayer;
    public readonly DoneCallback Callback;

    public AbstractEffectParams(
        Vector3? targetPosition = null,
        Quaternion? targetRotation = null,
        GameObject targetObject = null,
        GameObject targetPrefab = null,
        Material targetMaterial = null,
        int? targetLayer = null,
        DoneCallback callback = null
        ) : this() {
        TargetPosition = targetPosition;
        TargetRotation = targetRotation;
        TargetObject = targetObject;
        TargetPrefab = targetPrefab;
        TargetMaterial = targetMaterial;
        TargetLayer = targetLayer;
        Callback = callback;
    }

    public Vector3 GetTargetPositionOr(Vector3? def = null) {
        if (TargetPosition.HasValue) return TargetPosition.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetPosition");
    }

    public Quaternion GetTargetRotationOr(Quaternion? def = null) {
        if (TargetRotation.HasValue) return TargetRotation.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetRotation");
    }

    public bool HasTargetRotationOr(Quaternion? def = null) {
        if (TargetRotation != null) return true;
        if (def.HasValue) return true;
        return false;
    }

    public GameObject GetTargetObjectOr(GameObject def = null) {
        if (TargetObject != null) return TargetObject;
        if (def != null) return def;
        throw new ArgumentException("Missing parameter TargetObject");
    }

    public GameObject GetTargetPrefabOr(GameObject def = null) {
        if (TargetPrefab != null) return TargetPrefab;
        if (def != null) return def;
        throw new ArgumentException("Missing parameter TargetPrefab");
    }

    public Material GetTargetMaterialOr(Material def = null) {
        if (TargetMaterial != null) return TargetMaterial;
        if (def != null) return def;
        throw new ArgumentException("Missing parameter TargetMaterial");
    }

    public int GetTargetLayerOr(int? def = null) {
        if (TargetLayer.HasValue) return TargetLayer.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetLayer");
    }

    public void CallDoneCallback() {
        Callback?.Invoke();
    }

}
