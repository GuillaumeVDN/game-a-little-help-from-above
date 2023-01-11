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
        // set correct checkpoint
        if (checkpoint.Type == CheckpointType.PUZZLE) {
            CurrentCheckpointPuzzle = checkpoint;
        } else if (checkpoint.Type == CheckpointType.PLATFORM) {
            CurrentCheckpointPlatform = checkpoint;
        }

        // remove objects if needed
        foreach (var obj in checkpoint.RemoveObjectsOnActivate) {
            Destroy(obj);
        }
    }

    public void ResetCheckpoint(CheckpointType restriction) {
        // find allowed checkpoint
        var checkpoint = restriction switch {
            CheckpointType.PUZZLE => CurrentCheckpointPuzzle,
            _ => CurrentCheckpointPlatform ?? CurrentCheckpointPuzzle
        };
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

        if (pickup.ReleaseObject()?.GetComponent<ObjectCheckpointData>() is var released) {
            released.ResetPositionAndRotation();
        }
        /*var releasedData = pickup.ReleaseObject()?.GetComponent<ObjectCheckpointData>();
        if (releasedData) {
            releasedData.ResetPositionAndRotation();
        }*/

        // teleport objects back to their initial position
        if (restriction == CheckpointType.PUZZLE) {
            var datas = FindObjectsOfType<ObjectCheckpointData>();
            foreach (var data in datas) {
                data.ResetPositionAndRotation();
            }
        }
    }

}
