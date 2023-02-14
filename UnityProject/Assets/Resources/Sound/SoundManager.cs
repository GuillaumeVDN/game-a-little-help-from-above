using System.Collections.Generic;
using FMODUnity;
using UnityEngine;

public enum Sound {
    Ping,
}

public enum TargetSystem {
    PC,
    VR
}

public class SoundManager : MonoBehaviour {

    private Dictionary<Sound, string> PATHS = new() {
        { Sound.Ping, "event:/UI/Ping" }
    };
    private Dictionary<TargetSystem, FMOD.Studio.System> STUDIOS;

    private void Awake() {
        STUDIOS = new() {
            { TargetSystem.PC, RuntimeManager.StudioSystemPC },
            { TargetSystem.VR, RuntimeManager.StudioSystemVR},
        };
    }

    public void PlaySoundAt(TargetSystem system, Sound sound, Vector3 position) {
        //RuntimeManager.PlayOneShot(PATHS[sound], position);

        // create event instance and set properties
        RuntimeManager.StudioSystemVR.getEvent(PATHS[sound], out var eventDescription);

        Debug.Log("found event in vr system " + PATHS[sound] + " = " + eventDescription);

        eventDescription.createInstance(RuntimeManager.StudioSystemVR, out var instance);


        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        RuntimeManager.instance.eventPositionWarnings.Add(instance);

        // start and release immediately
        instance.start();
        instance.release();

        Debug.Log("played sound " + sound);
        
        
        
        //RuntimeManager.PlayOneShot(PATHS[sound], position);

        // create event instance and set properties
        RuntimeManager.StudioSystemPC.getEvent(PATHS[sound], out eventDescription);

        Debug.Log("found event in pc system " + PATHS[sound] + " = " + eventDescription);

        eventDescription.createInstance(RuntimeManager.StudioSystemPC, out instance);


        instance.set3DAttributes(RuntimeUtils.To3DAttributes(position));
        RuntimeManager.instance.eventPositionWarnings.Add(instance);

        // start and release immediately
        instance.start();
        instance.release();

        Debug.Log("played sound " + sound + " to other device");
    }

    public void PlaySoundAt(TargetSystem system, Sound sound, GameObject target) {
        //RuntimeManager.PlayOneShotAttached(PATHS[sound], target);
        PlaySoundAt(system, sound, target.transform.position);
    }

}
