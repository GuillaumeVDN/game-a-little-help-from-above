using UnityEngine;
using Valve.VR;
using Valve.VR.InteractionSystem;

public class CrankHandPoser : MonoBehaviour {

    [SerializeField] private SteamVR_Skeleton_Poser Poser;
    [SerializeField] private Transform Handle;
    [SerializeField] private Interactable Interactable;

    private Hand _attachedHand;

    void Start() {
        Interactable.onAttachedToHand += hand => {
            _attachedHand = hand;
            _attachedHand.skeleton.BlendToPoser(Poser);
        };
        Interactable.onDetachedFromHand += hand => _attachedHand = null;
    }

    void Update() {
        _attachedHand?.transform.SetPositionAndRotation(Handle.transform.position, Handle.transform.rotation);
    }

}
