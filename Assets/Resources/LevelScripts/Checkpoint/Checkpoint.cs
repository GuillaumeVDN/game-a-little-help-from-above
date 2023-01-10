using UnityEngine;

[System.Serializable]
public class Checkpoint {

    [field: SerializeField] public Transform Point { get; set; }
    [field: SerializeField] public CheckpointType Type { get; set; } = CheckpointType.PLATFORM;

    public override string ToString() {
        return "(" + Type + ", " + Point.position + ")";
    }

}

public enum CheckpointType {
    PUZZLE,
    PLATFORM
}
