using FMODUnity;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPing : MonoBehaviour {

    [SerializeField] private float RotationSpeed;
    [SerializeField] private float UpDownSpeed;
    [SerializeField] private float TimeToLive = 3;

    public Interactable Interactable;
    public Outline Outline;

    private float _currentTime = 0f;

    void Start() {
        FindObjectOfType<SoundManager>().PlaySoundAt(TargetSystem.VR, Sound.Ping, gameObject);
    }

    void Update() {
        // deal with time to live
        _currentTime += Time.deltaTime;
        if (_currentTime > TimeToLive) {
            Delete();
        }
    }

    public void Delete() {
        if (Interactable) {
            Interactable.StopHighlight();
        }
        if (Outline) {
            Outline.enabled = false;
        }
        Destroy(this.gameObject);
    }

}
