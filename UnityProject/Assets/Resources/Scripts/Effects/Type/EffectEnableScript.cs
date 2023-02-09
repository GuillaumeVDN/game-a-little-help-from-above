using UnityEngine;

public class EffectEnableScript : AbstractEffect {

    [SerializeField] private Behaviour Script;
    [SerializeField] private bool Enable = true;
    [SerializeField] private float PingTime = 3f;

    public override void Apply(DoneCallback callback = null) {
        Script.enabled = Enable;
        if (Script.GetComponent<Outline>()) {
            StartCoroutine(Script.GetComponent<Outline>().Highlight(PingTime));
        }
        callback?.Invoke(Result.Empty);
    }

}
