using UnityEngine;

public class PlayerHealth : MonoBehaviour {
 
    [SerializeField] private float MaxHealth = 5f;
    [SerializeField] private float Health;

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
