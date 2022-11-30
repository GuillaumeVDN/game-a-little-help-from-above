using UnityEngine;

public class EffectTransformSetObject : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Vector3 Position;
    [SerializeField] private Quaternion Rotation;

    public override void Apply(DoneCallback callback = null) {
        TargetObject.transform.position = Position;
        if (Rotation != null) {
            TargetObject.transform.rotation = Rotation;
        }

        callback?.Invoke(Result.Empty);
    }

}
