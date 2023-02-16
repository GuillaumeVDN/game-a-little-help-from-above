using System;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class EffectAddOrRemoveComponent : AbstractEffect {

    public enum ClassType {
        IgnoreHovering
    }

    public Dictionary<ClassType, Type> TypeDictionary = new() {
        { ClassType.IgnoreHovering, typeof(IgnoreHovering) },
        };

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private ClassType ComponentType;
    [SerializeField] private bool Add = true;
    
    [SerializeField] private float HighlightTime = 3f;
    [SerializeField] private SoundToPlay SoundToPlay;

    public override void Apply(DoneCallback callback = null) {
        Type component = TypeDictionary[ComponentType];
        if (Add) {
            if (!TargetObject.GetComponent(component)) {
                TargetObject.AddComponent(component);
            }
        } else {
            if (TargetObject.GetComponent(component)) {
                Destroy(TargetObject.GetComponent(component));
            }
        }

        HighlightObject(TargetObject, HighlightTime);
        SoundToPlay?.Play(TargetObject);

        callback?.Invoke(Result.Empty);
    }
}
