using UnityEngine;

public class EffectSetObjectColorAndLayer : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Material Material;
    [SerializeField] private string Layer;

    private int _layer;

    void Start() {
        _layer = Layer?.Length > 0 ? LayerMask.NameToLayer(Layer) : -1;
    }

    public override void Apply(DoneCallback callback = null) {
        ApplyRec(TargetObject);
        callback?.Invoke(Result.Empty);
    }

    private void ApplyRec(GameObject obj) {
        var renderer = obj.GetComponent<Renderer>();
        if (renderer) {
            renderer.material = Material;
        }
        if (_layer != -1) {
            obj.layer = _layer;
        }

        foreach (Transform child in obj.transform) {
            ApplyRec(child.gameObject);
        }
    }

}
