using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public enum Output {
    PC, VR, Both
}

public enum Sound {
    Ping,
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Output, FMOD.Studio.System[]> _studios;
    private Dictionary<Sound, string> _paths;

    void Start() {
        _studios = new() {
            { Output.PC, new [] { RuntimeManager.StudioSystemPC } },
            { Output.VR, new [] { RuntimeManager.StudioSystemVR } },
            { Output.Both, new [] { RuntimeManager.StudioSystemPC, RuntimeManager.StudioSystemVR } }
        };
        _paths = new() {
            { Sound.Ping, "event:/UI/Ping" },
        };
    }

    public void Play(Sound sound, Vector3 position, Output output) {
        foreach (var studio in _studios[output]) {
            RuntimeManager.PlayOneShot(studio, _paths[sound], position);
        }
    }

}
