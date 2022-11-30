using UnityEngine;

public class EffectAddTransformObject : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Vector3 PositionAdd;
    [SerializeField] private Quaternion RotationAdd;

    public override void Apply(DoneCallback callback = null) {
        TargetObject.transform.position += PositionAdd;
        if (RotationAdd != null) {
            TargetObject.transform.rotation *= RotationAdd;
        }

        callback?.Invoke(Result.Empty);
    }

}
