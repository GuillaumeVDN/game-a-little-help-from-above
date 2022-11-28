using UnityEngine;

public class EffectInstanciatePrefab : AbstractEffect {

    [SerializeField] private GameObject FixedPrefab;
    [SerializeField] private Vector3 FixedPosition;
    [SerializeField] private Quaternion FixedRotation;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        var prefab = parameters.GetTargetPrefabOr(FixedPrefab);
        var position = parameters.GetTargetPositionOr(FixedPosition);
        var rotation = parameters.HasTargetRotationOr(FixedRotation) ? parameters.GetTargetRotationOr(FixedRotation) : Quaternion.identity;

        var obj = Instantiate(prefab, position, rotation);

        callback?.Invoke(new(resultObject: obj));
    }

}
