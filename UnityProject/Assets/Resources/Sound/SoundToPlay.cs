using System;
using UnityEngine;

[Serializable]
public class SoundToPlay {
    
    [SerializeField] private Sound Sound;
    [SerializeField] private TargetOutput Output;

    public void Play(GameObject position) => Play(position.transform.position);
    public void Play(Transform position) => Play(position.position);
    public void Play(Vector3 position) {
        GameObject.FindObjectOfType<SoundManager>().Play(Sound, position, Output);
    }
    
}
