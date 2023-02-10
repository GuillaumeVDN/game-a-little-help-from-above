using UnityEngine;

public class EffectEnableScript : AbstractEffect {

    [SerializeField] private Behaviour Behaviour;
    [SerializeField] private bool Enable = true;
    [SerializeField] private float PingTime = 3f;

    public override void Apply(DoneCallback callback = null) {
        Behaviour.enabled = Enable;
        if (Behaviour.GetComponent<Outline>()) {
            StartCoroutine(Behaviour.GetComponent<Outline>().Highlight(PingTime));
        }
        callback?.Invoke(Result.Empty);
    }

}
