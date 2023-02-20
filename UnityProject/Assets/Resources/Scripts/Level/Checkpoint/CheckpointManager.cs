using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CheckpointManager : MonoBehaviour {

    [SerializeField] private SoundToPlay SoundOnPuzzleCheckpoint;
    [SerializeField] private SoundToPlay SoundOnPuzzleCheckpointReset;

    public CheckpointData CurrentCheckpointPuzzle { get; private set; } = null;
    public CheckpointData CurrentCheckpointPlatform { get; private set; } = null;

    private HashSet<CheckpointData> _calledPuzzleCheckpoints = new();

    void Update() {
        if (Input.GetButtonDown("Reset")) {
            ResetCheckpoint(CheckpointType.PUZZLE);
            SoundOnPuzzleCheckpointReset?.Play(CurrentCheckpointPuzzle.Point);
        }
    }

    public void SetCurrentCheckpoint(CheckpointData checkpoint) => SetCurrentCheckpoint(checkpoint, false);
    public void SetCurrentCheckpoint(CheckpointData checkpoint, bool isInitial) {
        bool knownPuzzleCheckpoint = !_calledPuzzleCheckpoints.Add(checkpoint);
        
        // mark as active checkpoint(s)
        if (checkpoint.Type == CheckpointType.PUZZLE && !knownPuzzleCheckpoint) {
            CurrentCheckpointPuzzle = checkpoint;
        }
        CurrentCheckpointPlatform = checkpoint;

        // remove objects if needed, enable/disable scripts, and apply effects
        foreach (var obj in checkpoint.RemoveObjectsOnActivate)
            Destroy(obj);
        foreach (var script in checkpoint.EnableScriptsOnActivate)
            script.enabled = true;
        foreach (var script in checkpoint.DisableScriptsOnActivate)
            script.enabled = false;
        checkpoint.EffectsOnActivate?.Apply();
        
        // sound
        if (checkpoint.Type == CheckpointType.PUZZLE && !isInitial && !knownPuzzleCheckpoint)
            SoundOnPuzzleCheckpoint?.Play(checkpoint.Point);
    }

    public void ResetCheckpoint(CheckpointType restriction) {
        // find allowed checkpoint
        var checkpoint = restriction switch {
            CheckpointType.PUZZLE => CurrentCheckpointPuzzle,
            _ => CurrentCheckpointPlatform ?? CurrentCheckpointPuzzle,
        };
        if (checkpoint == null)
            return;

        // teleport player
        var playerPC = GameObject.Find("PlayerPC");
        var point = checkpoint.Point.transform;
        var rot = point.rotation;

        playerPC.transform.SetPositionAndRotation(point.position, rot);
        playerPC.GetComponent<PlayerPCCamera>().SetRotation(rot);

        // reset grabbed objects
        var pickup = playerPC.GetComponentInChildren<PlayerPCInteraction>();
        var released = pickup.ReleaseObject()?.GetComponent<ObjectCheckpointData>();
        released?.ResetPositionAndRotation();

        // teleport objects back to their initial position
        if (restriction == CheckpointType.PUZZLE) {
            var data = FindObjectsOfType<ObjectCheckpointData>();
            foreach (var d in data) {
                d.ResetPositionAndRotation();
            }
        }
    }

}
