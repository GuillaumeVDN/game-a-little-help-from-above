using UnityEngine;

public delegate void DoneCallback(Result result);

public abstract class AbstractEffect : MonoBehaviour {

    public abstract void Apply(DoneCallback callback = null);
    public virtual void CancelActive() {}

}
