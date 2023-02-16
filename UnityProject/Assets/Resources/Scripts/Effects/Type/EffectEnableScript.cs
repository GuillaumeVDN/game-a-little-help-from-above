using UnityEngine;

public class EffectEnableScript : AbstractEffect {

    [SerializeField] private Behaviour Behaviour;
    [SerializeField] private bool Enable = true;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    public override void Apply(DoneCallback callback = null) {
        Behaviour.enabled = Enable;
        
        HighlightObject(Behaviour.gameObject, HighlightTime);
        SoundToPlay?.Play(Behaviour.gameObject);

        callback?.Invoke(Result.Empty);
    }

}
