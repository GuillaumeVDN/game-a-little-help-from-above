using System.Collections;
using UnityEngine;

public class EffectMoveObject : AbstractEffect {

    [SerializeField] private GameObject FixedObject;
    [SerializeField] private Vector3 FixedPosition;
    [SerializeField] private Vector3 FixedPositionB;
    [SerializeField] private float Speed = 1f;

    private bool _running = false;

    public override void Apply(Params parameters, DoneCallback callback = null) {
        if (_running) {
            return;
        }
        _running = true;

        var obj = parameters.GetTargetObjectOr(FixedObject);
        var positionB = parameters.GetTargetPositionBOr(FixedPositionB);
        Vector3 position;
        if (parameters.HasTargetPositionOr(FixedPosition)) {
            position = parameters.GetTargetPositionOr(FixedPosition);
            obj.transform.position = position;
        } else {
            position = obj.transform.position;
        }

        StartCoroutine(Run(obj, position, positionB, callback));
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
