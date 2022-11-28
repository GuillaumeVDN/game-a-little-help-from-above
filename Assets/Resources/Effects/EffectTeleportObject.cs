using UnityEngine;

public class EffectTeleportObject : AbstractEffect {

    [SerializeField] private GameObject FixedObject;
    [SerializeField] private Vector3 FixedPosition;
    [SerializeField] private Quaternion FixedRotation;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        var obj = parameters.GetTargetObjectOr(FixedObject);
        var position = parameters.GetTargetPositionOr(FixedPosition);

        obj.transform.position = position;
        if (parameters.HasTargetRotationOr(FixedRotation)) {
            obj.transform.rotation = parameters.GetTargetRotationOr(FixedRotation);
        }

        callback?.Invoke(Result.Empty);
    }

}
