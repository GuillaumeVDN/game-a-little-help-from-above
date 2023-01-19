using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlayerPCPingVisual : MonoBehaviour {

    [SerializeField] private float RotationSpeed;
    [SerializeField] private float UpDownSpeed;
    [SerializeField] private float TimeToLive = 3;
    public Interactable Interactable;
    public Outline Outline;

    private float _currentTime = 0;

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
