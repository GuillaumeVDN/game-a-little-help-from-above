using UnityEngine;
using Valve.VR.InteractionSystem;

public delegate void DoneCallback(Result result);

public abstract class AbstractEffect : MonoBehaviour {

    private PlayerPCInteraction _pcInteraction;
    private PlayerPCMovement _pcMovement;
    private VRHandHoldUpdate[] _vrHandHoldUpdate;
    
    void Start() {
        _pcMovement = FindObjectOfType<PlayerPCMovement>();
        _vrHandHoldUpdate = FindObjectsOfType<VRHandHoldUpdate>();
    }

    public abstract void Apply(DoneCallback callback = null);
    public virtual void CancelActive() {}

    protected void HighlightObject(GameObject obj, float time) => HighlightObject(obj.transform, time);
    protected void HighlightObject(Transform obj, float time) {
        var routine = obj.GetComponent<Outline>()?.Highlight(time);
        if (routine != null) {
            StartCoroutine(routine);
        }
    }

    protected void DetachObjectFromPlayers(GameObject obj) {
        if (!_pcInteraction)
            _pcInteraction = FindObjectOfType<PlayerPCInteraction>();
        
        if (_pcInteraction.PickedUpObject == obj)
            _pcInteraction.ReleaseObject();
        else
            foreach (var hand in _vrHandHoldUpdate)
                if (hand.HeldObject == obj)
                    hand.DetachHeldObject();
    }

    protected void FixPCToGroundFor(Transform obj) =>
        _pcMovement.RedetecteGroundedHitAndFixToGroundHitYIfNeeded(obj.name);

}
