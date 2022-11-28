using UnityEngine;

[System.Serializable]
public struct Checkpoint {

    [field: SerializeField] public Transform Point { get; set; }
    [field: SerializeField] public bool AlreadyActivated { get; set; }

    public Checkpoint(Transform point) {
        Point = point;
        AlreadyActivated = false;
    }

}
