using UnityEngine;

public class EffectChangeColor : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Material Material;
    [SerializeField] private int Layer;

    public override void Apply(DoneCallback callback = null) {
        ApplyRec(TargetObject);
        callback?.Invoke(Result.Empty);
    }

    private static void ApplyRec(GameObject obj) {
        var renderer = obj.GetComponent<Renderer>();
        if (renderer) {
            renderer.material = Material;
        }
        obj.layer = Layer;

        foreach (Transform child in obj.transform) {
            ApplyRec(child.gameObject);
        }
    }

}
