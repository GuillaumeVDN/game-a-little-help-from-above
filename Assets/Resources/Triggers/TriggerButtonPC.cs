using System.Linq;
using UnityEngine;

public class TriggerButtonPC : MonoBehaviour {

    public float TriggerRadius = 0.1f;
    public AbstractEffect Effect;

    private Transform Press;
    private GameObject PlayerPC;

    void Start() {
        Press = transform.Find("Press");
        PlayerPC = GameObject.Find("PlayerPC");
    }

    void Update() {
        if (Input.GetKeyDown(KeyCode.Mouse0)) {
            var colliders = Physics.OverlapSphere(Press.position, TriggerRadius);
            if (colliders.FirstOrDefault(c => c.gameObject == PlayerPC) != null) {
                Debug.Log("Clicked on button");
                Effect.Apply(AbstractEffectParams.Empty);
            }
        }
    }

}
