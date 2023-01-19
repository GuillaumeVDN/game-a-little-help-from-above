using UnityEngine;

public class EffectTransformAddObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private Vector3 PositionAdd;
    [SerializeField] private Vector3 RotationAdd;

    public override void Apply(DoneCallback callback = null) {
        if (PositionAdd != Vector3.zero) {
            TargetObject.position += PositionAdd;
        }
        if (RotationAdd != Vector3.zero) {
            TargetObject.rotation *= Quaternion.Euler(RotationAdd.x, RotationAdd.y, RotationAdd.z);
        }
        callback?.Invoke(Result.Empty);
    }

}
