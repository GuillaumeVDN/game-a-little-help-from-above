using UnityEngine;

public class EffectSetObjectColorAndLayer : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Material Material;
    [SerializeField] private string LayerName;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    private int _layer;

    void Start() {
        _layer = LayerName?.Length > 0 ? LayerMask.NameToLayer(LayerName) : -1;
    }

    public override void Apply(DoneCallback callback = null) {
        ApplyRec(TargetObject);

        HighlightObject(TargetObject, HighlightTime);
        SoundToPlay?.Play(TargetObject);

        callback?.Invoke(Result.Empty);
    }

    private void ApplyRec(GameObject obj) {
        if (obj.GetComponent<Renderer>() is var r && r)
            r.material = Material;
        if (_layer != -1)
            obj.layer = _layer;
        foreach (Transform child in obj.transform) {
            ApplyRec(child.gameObject);
        }
    }

}
