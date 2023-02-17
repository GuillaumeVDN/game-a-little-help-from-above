using System;
using System.Collections.Generic;
using FMOD.Studio;
using UnityEngine;

[Serializable]
public class SoundToPlay {
    
    [SerializeField] private Sound Sound = Sound.None;
    [SerializeField] private TargetOutput Output = TargetOutput.Both;

    private SoundManager _soundManager;
    private List<EventInstance> _active = null;
    
    private SoundManager SoundManager() {
        if (!_soundManager)
            _soundManager = GameObject.FindObjectOfType<SoundManager>();
        return _soundManager;
    }

    public void Play(GameObject position) => Play(position.transform.position);
    public void Play(Transform position) => Play(position.position);
    public void Play(Vector3 position) {
        if (Sound != Sound.None)
            SoundManager().Play(Sound, position, Output);
    }

    public void Start(GameObject position) => Start(position.transform.position);
    public void Start(Transform position)  => Start(position.position);
    public void Start(Vector3 position) {
        if (Sound != Sound.None && _active == null) {
            Debug.Log("start sound");
            _active = SoundManager().Start(Sound, position, Output);
        }
    }

    public void Stop() {
        if (_active != null) {
            Debug.Log("stop sound");
            _active.ForEach(ev => {
                ev.stop(STOP_MODE.ALLOWFADEOUT);
                ev.release();
            });
            _active = null;
        }
    }
    
}
