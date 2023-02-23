using UnityEngine;

public class EffectTransformSetObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;

    [SerializeField] private bool ResetVelocity = true;
    [SerializeField] private bool SetPosition;
    [SerializeField] private Vector3 TargetPosition;
    [SerializeField] private bool SetRotation;
    [SerializeField] private Vector3 TargetRotation;
    [SerializeField] private bool FixPlayerPCToGroundY;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    public override void Apply(DoneCallback callback = null) {
        // stop grabbing object
        DetachObjectFromPlayers(TargetObject.gameObject);

        // transform
        if (ResetVelocity) {
            var rb = TargetObject.GetComponent<Rigidbody>();
            if (rb)
                rb.velocity = new();
        }
        if (SetPosition)
            TargetObject.localPosition = TargetPosition;
        if (SetRotation)
            TargetObject.localRotation = Quaternion.Euler(TargetRotation.x, TargetRotation.y, TargetRotation.z);

        // re-save checkpoint data
        TargetObject.GetComponent<ObjectCheckpointData>()?.SavePositionAndRotation();
        
        // visuals and callback
        if (FixPlayerPCToGroundY)
            FixPCToGroundFor(TargetObject);
        HighlightObject(TargetObject, HighlightTime);
        SoundToPlay?.Play(TargetObject);
        callback?.Invoke(Result.Empty);
    }

}
