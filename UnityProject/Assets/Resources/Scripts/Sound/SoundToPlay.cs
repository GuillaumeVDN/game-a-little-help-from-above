using System;
using UnityEngine;

[Serializable]
public class SoundToPlay {
    
    [SerializeField] private Sound Sound = Sound.None;
    [SerializeField] private TargetOutput Output = TargetOutput.Both;

    public void Play(GameObject position) => Play(position.transform.position);
    public void Play(Transform position) => Play(position.position);
    public void Play(Vector3 position) {
        if (Sound != Sound.None)
            GameObject.FindObjectOfType<SoundManager>().Play(Sound, position, Output);
    }
    
}
