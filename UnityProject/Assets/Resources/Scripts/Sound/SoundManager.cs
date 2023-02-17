using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public enum TargetOutput {
    PC, VR, Both,
}

public enum Sound {
    None,
    Ping,
    PressurePlateDown,
    PressurePlateUp,
    ButtonDown,
    ButtonUp,
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Sound, string> _paths;

    void Start() {
        _paths = new() {
            { Sound.Ping, "event:/UI/Ping" },
            { Sound.PressurePlateDown, "event:/UI/PressurePlateDown" },
            { Sound.PressurePlateUp, "event:/UI/PressurePlateUp" },
            { Sound.ButtonDown, "event:/UI/ButtonDown" },
            { Sound.ButtonUp, "event:/UI/ButtonUp" },
        };
        
        // bind systems to correct output <= TODO find correct driver id
        OutputVars.PC.CoreSystem.setDriver(0);
        OutputVars.VR.CoreSystem.setDriver(1);
    }

    public void Play(Sound sound, Vector3 position, TargetOutput output) {
        if (sound == Sound.None)
            return;
        
        var path = _paths[sound];
        if (output is TargetOutput.Both or TargetOutput.PC)
            RuntimeManager.PlayOneShot(OutputSystem.PC, path, position);
        if (output is TargetOutput.Both or TargetOutput.VR)
            RuntimeManager.PlayOneShot(OutputSystem.VR, path, position);
    }

}
