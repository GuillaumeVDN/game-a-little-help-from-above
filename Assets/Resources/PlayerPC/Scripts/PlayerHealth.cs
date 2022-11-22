using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float MaxHealth { get; private set; } = 5f;
    public float Health { get; private set; }

    void Start() {
        Health = MaxHealth;
    }

    public void ReduceHealth(float reduceBy) {
        Health -= reduceBy;
        Debug.Log("Player Health = " + Health);
    }

    public void ResetHealth() {
        Health = MaxHealth;
    }

    public bool IsDead() {
        return Health <= 0;
    }
}
