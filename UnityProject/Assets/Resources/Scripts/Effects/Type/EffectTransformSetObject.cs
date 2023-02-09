using UnityEngine;
using Valve.VR.InteractionSystem;

public class EffectTransformSetObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private float PingTime = 3;

    [Header("Position")]
    [SerializeField] private bool SetPosition;
    [SerializeField] private Vector3 TargetPosition;

    [Header("Rotation")]
    [SerializeField] private bool SetRotation;
    [SerializeField] private Vector3 TargetRotation;

    public override void Apply(DoneCallback callback = null) {
        if (SetPosition) {
            TargetObject.position = TargetObject.parent ? TargetObject.parent.TransformPoint(TargetPosition) : TargetPosition;
        }
        if (SetRotation) {
            TargetObject.rotation = Quaternion.Euler(TargetRotation.x, TargetRotation.y, TargetRotation.z);
        }
        if (TargetObject.GetComponent<Interactable>()) {
            StartCoroutine(TargetObject.GetComponent<Interactable>().Highlight(PingTime));
        } else if (TargetObject.GetComponent<Outline>()) {
            StartCoroutine(TargetObject.GetComponent<Outline>().Highlight(PingTime));
        }
        callback?.Invoke(Result.Empty);
    }

}
