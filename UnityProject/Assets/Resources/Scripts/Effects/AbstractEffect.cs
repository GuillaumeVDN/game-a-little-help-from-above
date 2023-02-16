using UnityEngine;
using Valve.VR.InteractionSystem;

public delegate void DoneCallback(Result result);

public abstract class AbstractEffect : MonoBehaviour {

    public abstract void Apply(DoneCallback callback = null);
    public virtual void CancelActive() {}

    protected void HighlightObject(GameObject obj, float time) => HighlightObject(obj.transform, time);
    protected void HighlightObject(Transform obj, float time) {
        var routine =
            obj.GetComponent<Interactable>()?.Highlight(time)
            ?? obj.GetComponent<Outline>()?.Highlight(time);

        if (routine != null) {
            StartCoroutine(routine);
        }
    }

}
