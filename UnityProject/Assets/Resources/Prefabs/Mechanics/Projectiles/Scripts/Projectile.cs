using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour {

    private Vector3 Direction;
    private float Speed;
    private float TimeToLive;
    private float MaxDistance;

    private Vector3 _parentPosition;
    private float _startTime;
    private int _playerPCLayer;

    public void InitAndStart(Vector3 direction, float speed, float timeToLive, float maxDistance) {
        Direction = direction;
        Speed = speed;
        TimeToLive = timeToLive;
        MaxDistance = maxDistance;

        _startTime = Time.time;
        _parentPosition = transform.parent.position;
        _playerPCLayer = LayerMask.NameToLayer("PlayerPC");

        GetComponent<Rigidbody>().AddForce(Direction * Speed, ForceMode.VelocityChange);
        StartCoroutine(Tick());
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name.Contains("Dispenser")) {
            return;  // ignore collisions with other dispensers as well, happens when they are close
        }
        if (collision.gameObject.layer == _playerPCLayer) {  // reset player to checkpoint on hit
            FindObjectOfType<CheckpointManager>().ResetCheckpoint(CheckpointType.PLATFORM);
        }
        Destroy(gameObject);
    }

    private IEnumerator Tick() {
        for (;;) {
            // check if dead
            if (Time.time - _startTime >= TimeToLive || Vector3.Distance(_parentPosition, gameObject.transform.position) >= MaxDistance) {
                Destroy(gameObject);
                yield return null;
            }

            // rotate and wait
            transform.localRotation *= Quaternion.Euler(new(5f, 5f, 5f));
            yield return new WaitForSeconds(.05f);
        }
    }

}
