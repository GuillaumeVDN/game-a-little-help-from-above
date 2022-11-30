using UnityEngine;

public abstract class AbstractEffect : MonoBehaviour {

    public delegate void DoneCallback(Result result);

    public abstract void Apply(DoneCallback callback = null);

}
