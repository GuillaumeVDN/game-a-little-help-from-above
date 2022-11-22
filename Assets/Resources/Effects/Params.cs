using System;
using UnityEngine;

public struct Params {

    public static readonly Params Empty = new Params();

    public readonly Vector3? TargetPosition;
    public readonly Vector3? TargetPositionB;
    public readonly Quaternion? TargetRotation;
    public readonly Quaternion? TargetRotationB;
    public readonly GameObject TargetObject;
    public readonly GameObject TargetPrefab;
    public readonly Material TargetMaterial;
    public readonly int? TargetLayer;

    public Params(
        Vector3? targetPosition = null,
        Vector3? targetPositionB = null,
        Quaternion? targetRotation = null,
        Quaternion? targetRotationB = null,
        GameObject targetObject = null,
        GameObject targetPrefab = null,
        Material targetMaterial = null,
        int? targetLayer = null
        ) : this() {
        TargetPosition = targetPosition;
        TargetPositionB = targetPositionB;
        TargetRotation = targetRotation;
        TargetRotationB = targetRotationB;
        TargetObject = targetObject;
        TargetPrefab = targetPrefab;
        TargetMaterial = targetMaterial;
        TargetLayer = targetLayer;
    }

    public Vector3 GetTargetPositionOr(Vector3? def = null) {
        if (TargetPosition.HasValue) return TargetPosition.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetPosition");
    }

    public Vector3 GetTargetPositionBOr(Vector3? def = null) {
        if (TargetPositionB.HasValue) return TargetPositionB.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetPositionB");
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

    public Quaternion GetTargetRotationBOr(Quaternion? def = null) {
        if (TargetRotationB.HasValue) return TargetRotationB.Value;
        if (def.HasValue) return def.Value;
        throw new ArgumentException("Missing parameter TargetRotationB");
    }

    public bool HasTargetRotationBOr(Quaternion? def = null) {
        if (TargetRotationB != null) return true;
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

}
