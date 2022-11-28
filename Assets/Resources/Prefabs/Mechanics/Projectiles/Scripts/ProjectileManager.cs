using System.Collections;
using UnityEngine;

public class ProjectileManager : MonoBehaviour {

    [field: Header("Dispenser")]
    [field: SerializeField] public GameObject ParentDispenser { get; set; }

    [field: Header("Projectile")]
    [field: SerializeField] public Vector3 Direction { get; set; }
    [field: SerializeField] public float Speed { get; set; }
    [field: SerializeField] public float TimeToLive { get; set; }
    [field: SerializeField] public float MaxDistance { get; set; }
    [field: SerializeField] public float Damage { get; set; }

    private Vector3 _parentDispenserPosition;
    private float _startTime;

    void Start() {
        GetComponent<Rigidbody>().AddForce(Direction * Speed, ForceMode.VelocityChange);
        _startTime = Time.time;
        _parentDispenserPosition = ParentDispenser.transform.position;
        StartCoroutine(CheckAlive());
    }

    private void OnCollisionEnter(Collision collsion) {
        if (collsion.collider.gameObject.name == "PlayerPC") {
            GameObject player = collsion.collider.gameObject;
            player.GetComponent<PlayerHealth>().ReduceHealth(Damage);
            //StartCoroutine(player.GetComponent<PlayerPCMovement>().KnockbackPlayer(player.transform.position - transform.position));
        }
        Destroy(gameObject);
    }

    private IEnumerator CheckAlive() {
        for (;;) {
            // check if dead
            if (Time.time - _startTime >= TimeToLive || Vector3.Distance(_parentDispenserPosition, gameObject.transform.position) >= MaxDistance) {
                Destroy(gameObject);
            }
            yield return new WaitForSeconds(1f);
        }
    }

}
