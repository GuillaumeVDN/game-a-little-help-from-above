using UnityEngine;

public class EffectEnableScript : AbstractEffect {

    [SerializeField] private Behaviour Script;
    [SerializeField] private bool Enable = true;

    public override void Apply(DoneCallback callback = null) {
        Script.enabled = Enable;
        callback?.Invoke(Result.Empty);
    }

}
