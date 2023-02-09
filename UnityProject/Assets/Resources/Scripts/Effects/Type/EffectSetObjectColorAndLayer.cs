using UnityEngine;

public class EffectSetObjectColorAndLayer : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Material Material;
    [SerializeField] private string LayerName;
    [SerializeField] private float PingTime = 3f;

    private int _layer;

    void Start() {
        _layer = LayerName?.Length > 0 ? LayerMask.NameToLayer(LayerName) : -1;
    }

    public override void Apply(DoneCallback callback = null) {
        ApplyRec(TargetObject);
        if (TargetObject.GetComponent<Outline>()) {
            StartCoroutine(TargetObject.GetComponent<Outline>().Highlight(PingTime));
        }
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
