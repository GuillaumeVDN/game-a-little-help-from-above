using UnityEngine;

public abstract class AbstractEffect : MonoBehaviour {

    public delegate void DoneCallback(Result result);

    public void Apply() {
        Apply(Params.Empty);
    }

    public void Apply(DoneCallback callback) {
        Apply(Params.Empty, callback);
    }

    public abstract void Apply(Params parameters, DoneCallback callback = null);

}
