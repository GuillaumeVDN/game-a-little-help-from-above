using UnityEngine;

public class EffectInstantiatePrefab : AbstractEffect {

    [SerializeField] private GameObject Prefab;
    [SerializeField] private Vector3 Position;
    [SerializeField] private Quaternion Rotation;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    public override void Apply(DoneCallback callback = null) {
        var obj = Instantiate(Prefab, Position, Rotation != null ? Rotation : Quaternion.identity);
        
        HighlightObject(obj, HighlightTime);
        SoundToPlay?.Play(obj);
        
        callback?.Invoke(new(resultObject: obj));
    }

}
