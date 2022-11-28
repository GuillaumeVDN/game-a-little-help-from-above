using UnityEngine;

[System.Serializable]
public struct Checkpoint {

    [field: Header("Checkpoint settings")]
    [field: SerializeField] public GameObject Point { get; set; }
    [field: SerializeField] public bool AlreadyActivated { get; set; }

    public Checkpoint(GameObject point) {
        Point = point;
        AlreadyActivated = false;
    }

}
