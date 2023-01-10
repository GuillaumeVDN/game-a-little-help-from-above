using System;
using UnityEngine;

[Serializable]
public class CheckpointManager : MonoBehaviour {

    public Checkpoint CurrentCheckpointPuzzle { get; private set; } = null;
    public Checkpoint CurrentCheckpointPlatform { get; private set; } = null;

    void Update() {
        if (Input.GetButtonDown("Reset")) {
            ResetCheckpoint(CheckpointType.PUZZLE);
        }
    }

    public void SetCurrentCheckpoint(Checkpoint checkpoint) {
        if (checkpoint.Type == CheckpointType.PUZZLE) {
            CurrentCheckpointPuzzle = checkpoint;
        } else if (checkpoint.Type == CheckpointType.PLATFORM) {
            CurrentCheckpointPlatform = checkpoint;
        }
    }

    public void ResetCheckpoint(CheckpointType restriction) {
        // find allowed checkpoint
        var checkpoint = restriction switch {
            CheckpointType.PUZZLE => CurrentCheckpointPuzzle,
            _ => CurrentCheckpointPlatform ?? CurrentCheckpointPuzzle
        };
        Debug.Log("reset to " + restriction + ", checkpoint " + checkpoint + ", CurrentCheckpointPuzzle " + CurrentCheckpointPuzzle + ", CurrentCheckpointPlatform " + CurrentCheckpointPlatform);
        if (checkpoint == null) {
            return;
        }

        // teleport player
        var playerPC = GameObject.Find("PlayerPC");
        var point = checkpoint.Point.transform;
        var rot = point.rotation;

        playerPC.transform.SetPositionAndRotation(point.position, rot);
        playerPC.GetComponent<PlayerPCCamera>().SetRotation(rot);

        // reset grabbed objects
        var pickup = playerPC.GetComponent<PlayerPCPickUp>();
        var releasedData = pickup.ReleaseObject()?.GetComponent<ObjectCheckpointData>();
        if (releasedData) {
            releasedData.ResetPositionAndRotation();
        }

        // teleport objects
        if (restriction == CheckpointType.PUZZLE) {
            var datas = FindObjectsOfType<ObjectCheckpointData>();
            foreach (var data in datas) {
                data.ResetPositionAndRotation();
            }
        }
    }

}
