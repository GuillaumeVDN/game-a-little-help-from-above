using UnityEngine;

public class EffectTransformSetObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;

    [Header("Position")]
    [SerializeField] private bool SetPosition;
    [SerializeField] private Vector3 TargetPosition;

    [Header("Rotation")]
    [SerializeField] private bool SetRotation;
    [SerializeField] private Vector3 TargetRotation;

    public override void Apply(DoneCallback callback = null) {
        if (SetPosition) {
            TargetObject.position = TargetObject.parent.TransformPoint(TargetPosition);
        }
        if (SetRotation) {
            TargetObject.rotation = Quaternion.Euler(TargetRotation.x, TargetRotation.y, TargetRotation.z);
        }
        callback?.Invoke(Result.Empty);
    }

}
