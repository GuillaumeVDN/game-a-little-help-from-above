using FMOD;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public enum TargetOutput {
    PC, VR, Both,
}

public enum Sound {
    None,
    
    // UI
    UI_Ping,
    UI_HandLockForbidden,
    
    // triggers
    Triggers_PressurePlateDown,
    Triggers_PressurePlateUp,
    Triggers_ButtonDown,
    Triggers_ButtonUp,
    Triggers_CrankRotate,

    // physics
    Physics_ForbiddenZoneHit,
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Sound, string> _paths;

    void Start() {
        _paths = new() {
            // UI
            { Sound.UI_Ping, "event:/UI/Ping" },
            { Sound.UI_HandLockForbidden, "event:/UI/HandLockForbidden" },
            
            // triggers
            { Sound.Triggers_PressurePlateDown, "event:/Triggers/PressurePlateDown" },
            { Sound.Triggers_PressurePlateUp, "event:/Triggers/PressurePlateUp" },
            { Sound.Triggers_ButtonDown, "event:/Triggers/ButtonDown" },
            { Sound.Triggers_ButtonUp, "event:/Triggers/ButtonUp" },
            { Sound.Triggers_CrankRotate, "event:/Triggers/CrankRotate" },
            
            // physics
            { Sound.Physics_ForbiddenZoneHit, "event:/Physics/ForbiddenZoneHit" },
        };
        
        // bind systems to correct output <= TODO find correct driver id
        OutputVars.PC.CoreSystem.setDriver(0);
        OutputVars.VR.CoreSystem.setDriver(1);
    }

    public void PlayOneShot(Sound sound, Vector3 position, TargetOutput output) {
        if (sound == Sound.None)
            return;
        
        var path = _paths[sound];
        if (output is TargetOutput.Both or TargetOutput.PC)
            RuntimeManager.PlayOneShot(OutputSystem.PC, path, position);
        if (output is TargetOutput.Both or TargetOutput.VR)
            RuntimeManager.PlayOneShot(OutputSystem.VR, path, position);
    }

    public List<EventInstance> Start(Sound sound, Vector3 position, TargetOutput output) {
        if (sound == Sound.None)
            return new(0);

        var instances = new List<EventInstance>(output is TargetOutput.Both ? 2 : 1);
        string path = _paths[sound];
        var pos = position.To3DAttributes();

        if (output is TargetOutput.Both or TargetOutput.PC)
            instances.Add(Start(path, pos, OutputSystem.PC));
        if (output is TargetOutput.Both or TargetOutput.VR)
            instances.Add(Start(path, pos, OutputSystem.VR));
        
        return instances;
    }

    private static EventInstance Start(string path, ATTRIBUTES_3D position, OutputSystem output) {
        EventInstance instance = RuntimeManager.CreateInstance(output, RuntimeManager.PathToGUID(output, path));
        instance.set3DAttributes(position);
        instance.start();
        return instance;
    }

}
