using System.Collections.Generic;
using UnityEngine;

public class EffectTransformFromToObjectCollider : MonoBehaviour {

    [SerializeField] LayerMask Mask;

    public List<GameObject> Colliding { get; } = new();

    void OnCollisionEnter(Collision collision) {
        if (IsLayer(collision.gameObject)) {
            Colliding.Add(collision.gameObject);
        }
    }

    void OnCollisionExit(Collision collision) {
        if (IsLayer(collision.gameObject)) {
            Colliding.Remove(collision.gameObject);
        }
    }

    private bool IsLayer(GameObject obj) {
        return Mask == (Mask | (1 << obj.layer));
    }

}
