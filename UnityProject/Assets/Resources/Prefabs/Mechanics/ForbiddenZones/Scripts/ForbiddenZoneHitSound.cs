using System.Collections.Generic;
using UnityEngine;

public class ForbiddenZoneHitSound : MonoBehaviour {

    [SerializeField] private SoundToPlay SoundOnHit;

    private HashSet<GameObject> _colliding = new();

    private void OnCollisionEnter(Collision collision) {
        if (_colliding.Add(collision.gameObject)) {
            SoundOnHit?.Play(collision.gameObject);
        }
    }

    private void OnCollisionExit(Collision collision) {
        _colliding.Remove(collision.gameObject);
    }

}
