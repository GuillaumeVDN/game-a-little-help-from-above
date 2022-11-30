using System.Collections;
using UnityEngine;

public class EffectMoveObject : AbstractEffect {

    [SerializeField] private GameObject TargetObject;
    [SerializeField] private Vector3 StartPosition;
    [SerializeField] private Vector3 EndPosition;
    [SerializeField] private float Speed = 1f;

    private bool _running = false;

    public override void Apply(DoneCallback callback = null) {
        if (_running) return;
        _running = true;

        var start = StartPosition;
        if (start != null) {
            TargetObject.transform.position = start;
        } else {
            start = TargetObject.transform.position;
        }

        StartCoroutine(Run(TargetObject, start, EndPosition, callback));
    }

    private IEnumerator Run(GameObject obj, Vector3 position, Vector3 positionB, DoneCallback callback = null) {
        var step = (positionB - position).normalized * Speed;
        var remaining = Vector3.Distance(position, positionB);
        for (;;) {
            var s = step * Time.deltaTime;
            obj.transform.position += s;
            if ((remaining -= s.magnitude) <= 0f) {
                StopAllCoroutines();
                _running = false;
                callback?.Invoke(Result.Empty);
            }
            yield return null;
        }
    }

}
