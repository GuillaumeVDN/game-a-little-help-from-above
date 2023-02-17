using System;
using UnityEngine;

[System.Serializable]
public class CheckpointData {

    [SerializeField] public Transform Point;
    [SerializeField] public Transform FlagPoint;
    [SerializeField] public CheckpointType Type = CheckpointType.PLATFORM;
    [SerializeField] public GameObject[] RemoveObjectsOnActivate = new GameObject[0];
    [SerializeField] public MonoBehaviour[] EnableScriptsOnActivate = new MonoBehaviour[0];
    [SerializeField] public MonoBehaviour[] DisableScriptsOnActivate = new MonoBehaviour[0];
    [SerializeField] public EffectList EffectsOnActivate;

    public override string ToString() {
        return "(" + Type + ", " + Point.position + ")";
    }

    protected bool Equals(CheckpointData other) {
        return Equals(Point, other.Point) && Type == other.Type;
    }
    public override bool Equals(object obj) {
        if (ReferenceEquals(null, obj))
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj.GetType() != this.GetType())
            return false;
        return Equals((CheckpointData)obj);
    }
    public override int GetHashCode() {
        return HashCode.Combine(Point, (int) Type);
    }

}

public enum CheckpointType {
    PUZZLE,
    PLATFORM
}
