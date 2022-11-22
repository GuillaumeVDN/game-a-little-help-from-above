using UnityEngine;

public class EffectChangeColor : AbstractEffect {

    public GameObject FixedObject;
    public Material FixedMaterial;
    public int FixedLayer;

    public override AbstractEffectResult Apply(AbstractEffectParams parameters) {
        var obj = parameters.GetTargetObjectOr(FixedObject);
        var mat = parameters.GetTargetMaterialOr(FixedMaterial);
        var layer = parameters.GetTargetLayerOr(FixedLayer);

        ApplyRec(obj, mat, layer);

        return AbstractEffectResult.Empty;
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
