using UnityEngine;

public class EffectTransformAddObject : AbstractEffect {

    [SerializeField] private Transform TargetObject;
    [SerializeField] private Vector3 PositionAdd;
    [SerializeField] private Vector3 RotationAdd;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    public override void Apply(DoneCallback callback = null) {
       // stop grabbing object
       DetachObjectFromPlayers(TargetObject.gameObject);
        
        // transform
        if (PositionAdd != Vector3.zero)
            TargetObject.localPosition += PositionAdd;
        if (RotationAdd != Vector3.zero)
            TargetObject.localRotation *= Quaternion.Euler(RotationAdd.x, RotationAdd.y, RotationAdd.z);
        
        // re-save checkpoint data
        TargetObject.GetComponent<ObjectCheckpointData>()?.SavePositionAndRotation();

        // visuals and callback
        HighlightObject(TargetObject, HighlightTime);
        SoundToPlay?.Play(TargetObject);
        callback?.Invoke(Result.Empty);
    }

}
