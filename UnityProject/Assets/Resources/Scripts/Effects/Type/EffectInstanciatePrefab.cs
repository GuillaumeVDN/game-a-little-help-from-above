using UnityEngine;
using Valve.VR.InteractionSystem;

public class EffectInstanciatePrefab : AbstractEffect {

    [SerializeField] private GameObject Prefab;
    [SerializeField] private Vector3 Position;
    [SerializeField] private Quaternion Rotation;
    [SerializeField] private float PingTime = 3;

    public override void Apply(DoneCallback callback = null) {
        var obj = Instantiate(Prefab, Position, Rotation != null ? Rotation : Quaternion.identity);
        
        // highlight object that spawned
        if (obj.GetComponent<Interactable>()) {
            StartCoroutine(obj.GetComponent<Interactable>().Highlight(PingTime));
        } else if (obj.GetComponent<Outline>()) {
            StartCoroutine(obj.GetComponent<Outline>().Highlight(PingTime));
        }
        
        callback?.Invoke(new(resultObject: obj));
    }

}
