using System;
using UnityEngine;

[System.Serializable]
public class CheckpointManager : MonoBehaviour {

    [field: SerializeField] public Checkpoint CurrentCheckpoint { get; set; }
    [SerializeField] private int ResetDelaySeconds = 1;

    private DateTime _lastReset = DateTime.Now;

    void Update() {
        if (Input.GetButtonDown("Reset") && CurrentCheckpoint != null) {
            if ((DateTime.Now - _lastReset).TotalSeconds >= ResetDelaySeconds) {
                ResetCheckpoint(true, true);
                _lastReset = DateTime.Now;
            }
        }
    }

    public void ResetCheckpoint(bool resetPlayer, bool resetObjects) {
        if (CurrentCheckpoint == null) {
            return;
        }

        // teleport player
        if (resetPlayer) {
            var playerPC = GameObject.Find("PlayerPC");
            var point = CurrentCheckpoint.Point.transform;
            var rot = point.rotation;

            playerPC.transform.SetPositionAndRotation(point.position, rot);
            playerPC.GetComponent<PlayerPCCamera>().SetRotation(rot);
        }

        // teleport objects
        if (resetObjects) {
            var datas = FindObjectsOfType<ObjectCheckpointData>();
            foreach (var data in datas) {
                data.gameObject.transform.SetPositionAndRotation(data.InitialPosition, data.InitialRotation);
                var rb = data.gameObject.GetComponent<Rigidbody>();
                if (rb) {
                    rb.velocity = new();
                }
            }
        }
    }

}
