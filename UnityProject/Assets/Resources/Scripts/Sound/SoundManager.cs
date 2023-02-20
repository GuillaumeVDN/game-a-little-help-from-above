using FMOD;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public enum TargetOutput {
    PC, VR, Both,
}

public enum Sound {
    None = 0,
    
    // UI
    UI_Checkpoint = 1001,
    UI_CheckpointReset = 1005,
    UI_HandLockForbidden = 1002,
    UI_Ping = 1003,
    UI_LevelEnd = 1004,
    
    // objects
    Objects_ObjectSpawn = 4001,
    
    // triggers
    Triggers_ButtonDown = 2001,
    Triggers_ButtonUp = 2002,
    Triggers_CrankRotate = 2003,
    Triggers_PressurePlateDown = 2004,
    Triggers_PressurePlateUp = 2005,

    // physics
    Physics_ForbiddenZoneHit = 3001,
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Sound, string> _paths;
    
    void Start() {
        _paths = new() {
            // UI
            { Sound.UI_Checkpoint, "event:/UI/Checkpoint" },
            { Sound.UI_CheckpointReset, "event:/UI/CheckpointReset" },
            { Sound.UI_HandLockForbidden, "event:/UI/HandLockForbidden" },
            { Sound.UI_Ping, "event:/UI/Ping" },
            { Sound.UI_LevelEnd, "event:/UI/LevelEnd" },
            
            // objects
            { Sound.Objects_ObjectSpawn, "event:/Objects/ObjectSpawn" },
            
            // triggers
            { Sound.Triggers_ButtonDown, "event:/Triggers/ButtonDown" },
            { Sound.Triggers_ButtonUp, "event:/Triggers/ButtonUp" },
            { Sound.Triggers_CrankRotate, "event:/Triggers/CrankRotate" },
            { Sound.Triggers_PressurePlateDown, "event:/Triggers/PressurePlateDown" },
            { Sound.Triggers_PressurePlateUp, "event:/Triggers/PressurePlateUp" },
            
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
