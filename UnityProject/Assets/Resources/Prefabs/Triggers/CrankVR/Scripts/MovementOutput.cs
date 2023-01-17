using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class MovementOutput : MonoBehaviour {
    [field: SerializeField] public float TotalValue { get; protected set; } = 0;  // gives number of rotations done by the crank, can be negative
    [field: SerializeField] public float Step { get; set; }  // gives frame by frame rotation increment of the crank

}
