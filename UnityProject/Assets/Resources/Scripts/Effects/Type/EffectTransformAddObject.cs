using UnityEngine;

public class EffectTransformAddObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private Vector3 PositionAdd;
    [SerializeField] private Vector3 RotationAdd;
    [SerializeField] private float PingTime = 3f;
    
    public override void Apply(DoneCallback callback = null) {
        if (TargetObject.GetComponent<Outline>()) {
            StartCoroutine(TargetObject.GetComponent<Outline>().Highlight(PingTime));
        }
        if (PositionAdd != Vector3.zero) {
            TargetObject.localPosition += PositionAdd;
        }
        if (RotationAdd != Vector3.zero) {
            TargetObject.localRotation *= Quaternion.Euler(RotationAdd.x, RotationAdd.y, RotationAdd.z);
        }
        callback?.Invoke(Result.Empty);
    }

}
