using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour {

    [field: Header("Projectile")]
    [field: SerializeField] public Vector3 Direction { get; set; }
    [field: SerializeField] public float Speed { get; set; }
    [field: SerializeField] public float TimeToLive { get; set; }
    [field: SerializeField] public float MaxDistance { get; set; }
    [field: SerializeField] public float Damage { get; set; }

    public GameObject ParentDispenser;
    public CheckpointManager CheckpointManager;

    private Vector3 _parentDispenserPosition;
    private float _startTime;
    private int _playerPCLayer;

    void Start() {
        _startTime = Time.time;
        _parentDispenserPosition = ParentDispenser.transform.position;
        _playerPCLayer = LayerMask.NameToLayer("PlayerPC");

        GetComponent<Rigidbody>().AddForce(Direction * Speed, ForceMode.VelocityChange);
        StartCoroutine(Tick());
    }

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.name.Contains("Dispenser")) {
            return;  // ignore collisions with other dispensers as well, happens when they are close
        }
        if (collision.gameObject.layer == _playerPCLayer) {  // reset player to checkpoint on hit
            CheckpointManager.ResetCheckpoint(CheckpointType.PLATFORM);
        }
        Destroy(gameObject);
    }

    private IEnumerator Tick() {
        for (;;) {
            // check if dead
            if (Time.time - _startTime >= TimeToLive || Vector3.Distance(_parentDispenserPosition, gameObject.transform.position) >= MaxDistance) {
                Destroy(gameObject);
                yield return null;
            }

            // rotate and wait
            transform.localRotation *= Quaternion.Euler(new(5f, 5f, 5f));
            yield return new WaitForSeconds(.05f);
        }
    }

}
