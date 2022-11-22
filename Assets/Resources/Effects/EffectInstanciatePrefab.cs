using UnityEngine;

public class EffectInstanciatePrefab : AbstractEffect {

    public GameObject FixedPrefab;
    public Vector3 FixedPosition;
    public Quaternion FixedRotation;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        var prefab = parameters.GetTargetPrefabOr(FixedPrefab);
        var position = parameters.GetTargetPositionOr(FixedPosition);
        var rotation = parameters.HasTargetRotationOr(FixedRotation) ? parameters.GetTargetRotationOr(FixedRotation) : Quaternion.identity;

        var obj = Instantiate(prefab, position, rotation);

        callback?.Invoke(new(resultObject: obj));
    }

}
