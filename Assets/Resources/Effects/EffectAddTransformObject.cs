using UnityEngine;

public class EffectAddTransformObject : AbstractEffect {

    [SerializeField] private GameObject FixedObject;
    [SerializeField] private Vector3 FixedPositionAdd;
    [SerializeField] private Quaternion FixedRotationAdd;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        var obj = parameters.GetTargetObjectOr(FixedObject);
        var position = parameters.GetTargetPositionOr(FixedPositionAdd);

        obj.transform.position += position;
        if (parameters.HasTargetRotationOr(FixedRotationAdd)) {
            obj.transform.rotation *= parameters.GetTargetRotationOr(FixedRotationAdd);
        }

        callback?.Invoke(Result.Empty);
    }

}
