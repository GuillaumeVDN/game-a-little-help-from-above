using System;
using UnityEngine;

[Serializable]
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

            // reset grabbed objects
            var pickup = playerPC.GetComponent<PlayerPCPickUp>();
            var releasedData = pickup.ReleaseObject()?.GetComponent<ObjectCheckpointData>();
            if (releasedData) {
                releasedData.ResetPositionAndRotation();
            }
        }

        // teleport objects
        if (resetObjects) {
            var datas = FindObjectsOfType<ObjectCheckpointData>();
            foreach (var data in datas) {
                data.ResetPositionAndRotation();
            }
        }
    }

}
