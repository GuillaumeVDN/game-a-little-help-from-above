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

    void Start() {
        GetComponent<Rigidbody>().AddForce(Direction * Speed, ForceMode.VelocityChange);
        _startTime = Time.time;
        _parentDispenserPosition = ParentDispenser.transform.position;
        StartCoroutine(Tick());
    }

    private void OnCollisionEnter(Collision collsion) {
        if (collsion.collider.gameObject.layer == LayerMask.NameToLayer("PlayerPC")) {

            CheckpointManager.ResetCheckpoint(CheckpointType.PLATFORM);

            //GameObject player = collsion.collider.gameObject;
            //player.GetComponent<PlayerHealth>().ReduceHealth(Damage);
            
        }
        Destroy(gameObject);
    }

    private IEnumerator Tick() {
        for (;;) {
            // check if dead
            if (Time.time - _startTime >= TimeToLive || Vector3.Distance(_parentDispenserPosition, gameObject.transform.position) >= MaxDistance) {
                Destroy(gameObject);
            }
            // rotate
            transform.localRotation *= Quaternion.Euler(new(5f, 5f, 5f));
            // wait
            yield return new WaitForSeconds(.05f);
        }
    }

}
