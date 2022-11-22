using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    public Vector3 Direction;
    public float Speed;

    public float TimeToLive;
    public float MaxDistance;

    public float Damage;

    public GameObject ParentDispenser;

    private Vector3 ParentDispenserPosition;
    private float StartTime;

    void Start()
    {
        GetComponent<Rigidbody>().AddForce(Direction * Speed, ForceMode.VelocityChange);
        StartTime = Time.time;
        ParentDispenserPosition = ParentDispenser.transform.position;
        StartCoroutine(CheckAlive());
    }

    private void OnCollisionEnter(Collision collsion) {
        if(collsion.collider.gameObject.name == "PlayerPC") {
            GameObject player = collsion.collider.gameObject;
            player.GetComponent<PlayerHealth>().ReduceHealth(Damage);
            //StartCoroutine(player.GetComponent<PlayerPCMovement>().KnockbackPlayer(player.transform.position - transform.position));
        }
        Destroy(gameObject);
    }

    IEnumerator CheckAlive() {
        for (; ; ) {
            //check if dead
            if (Time.time - StartTime >= TimeToLive || Vector3.Distance(ParentDispenserPosition, gameObject.transform.position) >= MaxDistance) {
                Destroy(gameObject);
            }
            yield return new WaitForSeconds(1f);
        }
    }
}
