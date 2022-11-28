using UnityEngine;

public class EffectChangeColor : AbstractEffect {

    [SerializeField] private GameObject FixedObject;
    [SerializeField] private Material FixedMaterial;
    [SerializeField] private int FixedLayer;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        var obj = parameters.GetTargetObjectOr(FixedObject);
        var mat = parameters.GetTargetMaterialOr(FixedMaterial);
        var layer = parameters.GetTargetLayerOr(FixedLayer);

        ApplyRec(obj, mat, layer);

        callback?.Invoke(Result.Empty);
    }

    private static void ApplyRec(GameObject obj, Material mat, int layer) {
        var renderer = obj.GetComponent<Renderer>();
        if (renderer) {
            renderer.material = mat;
        }
        obj.layer = layer;

        foreach (Transform child in obj.transform) {
            ApplyRec(child.gameObject, mat, layer);
        }
    }

}
