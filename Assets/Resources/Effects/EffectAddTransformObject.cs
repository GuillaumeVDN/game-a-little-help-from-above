using UnityEngine;

public class EffectAddTransformObject : AbstractEffect {

    public GameObject FixedObject;
    public Vector3 FixedPositionAdd;
    public Quaternion FixedRotationAdd;

    public override AbstractEffectResult Apply(AbstractEffectParams parameters) {
        var obj = parameters.GetTargetObjectOr(FixedObject);
        var position = parameters.GetTargetPositionOr(FixedPositionAdd);

        obj.transform.position += position;
        if (parameters.HasTargetRotationOr(FixedRotationAdd)) {
            obj.transform.rotation *= parameters.GetTargetRotationOr(FixedRotationAdd);
        }

        return AbstractEffectResult.Empty;
    }

}
