using FMODUnity;
using System.Collections.Generic;
using UnityEngine;

public enum Sound {
    Ping,
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Sound, string> PATHS = new() {
        { Sound.Ping, "event:/UI/Ping" }
    };

    public void PlaySoundAt(Sound sound, Vector3 position) {
        RuntimeManager.PlayOneShot(PATHS[sound], position);
    }

    public void PlaySoundAt(Sound sound, GameObject target) {
        RuntimeManager.PlayOneShotAttached(PATHS[sound], target);
    }

}
