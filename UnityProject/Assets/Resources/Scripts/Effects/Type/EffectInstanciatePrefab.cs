using UnityEngine;

public class EffectInstanciatePrefab : AbstractEffect {

    [SerializeField] private GameObject Prefab;
    [SerializeField] private Vector3 Position;
    [SerializeField] private Quaternion Rotation;

    public override void Apply(DoneCallback callback = null) {
        var obj = Instantiate(Prefab, Position, Rotation != null ? Rotation : Quaternion.identity);

        callback?.Invoke(new(resultObject: obj));
    }

}
