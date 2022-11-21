using System.Collections;
using UnityEngine;

public class TriggerPressurePlatePC : MonoBehaviour {

    private const float PRESS_Y_MAX = 0.0065f;
    private const float PRESS_Y_MIN = 0f;
    private const float PRESS_ANIMATE_STEP = (PRESS_Y_MAX - PRESS_Y_MIN) / 10f;

    public AbstractEffect Effect;
    public bool OnlyOnEnter = false;

    private Transform Press;
    private GameObject PlayerPC;

    void Start() {
        Press = transform.Find("Press");
        PlayerPC = GameObject.Find("PlayerPC");
    }

    void OnTriggerEnter(Collider other) {
        if (other.gameObject == PlayerPC) {
            Effect.Apply();

            StopAllCoroutines();
            StartCoroutine(AnimatePressDown());
        }
    }

    void OnTriggerStay(Collider other) {
        if (!OnlyOnEnter) {
            Effect.Apply();
        }
    }

    void OnTriggerExit(Collider other) {
        if (other.gameObject == PlayerPC) {
            StopAllCoroutines();
            StartCoroutine(AnimatePressUp());
        }
    }

    private IEnumerator AnimatePressDown() {
        for (float y = Press.localPosition.y; y > PRESS_Y_MIN; y -= PRESS_ANIMATE_STEP) {
            Press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

    private IEnumerator AnimatePressUp() {
        for (float y = Press.localPosition.y; y < PRESS_Y_MAX; y += PRESS_ANIMATE_STEP) {
            Press.localPosition = new(0f, y, 0f);
            yield return null;
        }
    }

}
