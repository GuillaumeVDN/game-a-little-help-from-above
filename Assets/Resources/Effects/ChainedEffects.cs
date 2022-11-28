using UnityEngine;

public class ChainedEffects : AbstractEffect {

    [SerializeField] private AbstractEffect[] Effects;

    private bool _running = false;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        if (_running) {
            return;
        }
        _running = true;

        Run(0, callback);
    }

    private void Run(int index, DoneCallback callback = null) {
        if (index < Effects.Length) {
            Effects[index].Apply(result => {
                Run(index + 1, callback);
            });
        } else {
            _running = false;
            callback?.Invoke(Result.Empty);
        }
    }

}
