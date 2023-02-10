using System;
using UnityEngine;

public enum TranslatorType {
    Regular,
    InfiniteLoop,
    InfiniteBackAndForth
}

public class ObjectTranslator : MonoBehaviour {

    [SerializeField] private Transform ObjectToTranslate;
    [SerializeField] private MovementOutput MovementInput;
    [SerializeField] private Vector3[] LocalPositions = new Vector3[1];
    [SerializeField] private TranslatorType Type = TranslatorType.Regular;
    [SerializeField] private int InitialPointIndex = 0;
    [SerializeField] private int InitialSense = 1;
    [SerializeField] private float Gain = 1;

    private int _sense;  // after each Update(), will represent the sense used by this translator
    private int _targetIndex;  // after each Update(), will represent the targeted point, based upon _sense and previous state
    private int _lastInputSense = 0;  // before each Update(), will represent the last input sense (from MovementInput) at the end of the last Update()

    void Start() {
        _targetIndex = InitialPointIndex;
        _sense = InitialSense;
        _lastInputSense = _sense;
    }

    void Update() {
        Move(MovementInput.Step * Gain);
    }

    private void Move(float inputDistance) {
        if (inputDistance == 0f) {
            return;
        }

        // determine which sense and target index to use
        int inputSense = Math.Sign(inputDistance);

        if (Type is TranslatorType.Regular) {
            if ((_sense = inputSense) != _lastInputSense) {  // changed input sense, update target
                _targetIndex += _sense;
            }
            _lastInputSense = inputSense;
            if (_targetIndex < 0 || _targetIndex >= LocalPositions.Length) {  // reached extreme, don't move
                return;
            }
        }
        else if (Type is TranslatorType.InfiniteLoop) {
            if ((_sense = inputSense) != _lastInputSense) {  // changed input sense, update target and loop to end/start if required
                _targetIndex += _sense;
                EnsureTargetIndexLoop();
            }
            _lastInputSense = inputSense;
        }
        else if (Type is TranslatorType.InfiniteBackAndForth) {
            if (inputSense != _lastInputSense) {  // changed input sense, reverse it
                _sense *= -1;
                _targetIndex += _sense;
            }
            _lastInputSense = inputSense;
        }
        else return;

        // move towards target
        (bool, float) result = MoveToTarget(LocalPositions[_targetIndex], inputDistance);
        if (result.Item1) {  // reached target step

            // set new target
            if (Type is TranslatorType.Regular) {
                _targetIndex += _sense;
            }
            else if (Type is TranslatorType.InfiniteLoop) {
                _targetIndex += _sense;
                EnsureTargetIndexLoop();
            }
            else if (Type is TranslatorType.InfiniteBackAndForth) {
                _targetIndex += _sense;

                // if beyond limits, invert sense
                if (_targetIndex >= LocalPositions.Length) {
                    _sense *= -1;
                    _targetIndex = LocalPositions.Length - 2;
                } else if (_targetIndex < 0) {
                    _sense *= -1;
                    _targetIndex = 1;
                }
            }

            // keep moving
            if (result.Item2 != 0f) {
                Move(result.Item2);
            }
        }
    }

    private void EnsureTargetIndexLoop() {
        if (_targetIndex >= LocalPositions.Length) {
            _targetIndex = 0;
        } else if (_targetIndex < 0) {
            _targetIndex = LocalPositions.Length - 1;
        }
    }

    /**
     * returns (true if reached target, distance to keep moving)
     */
    private (bool, float) MoveToTarget(Vector3 targetPoint, float dist) {
        Vector3 diff = targetPoint - ObjectToTranslate.localPosition;
        Vector3 step = diff.normalized * Mathf.Abs(dist);
        float magnitudeDiff = diff.magnitude - step.magnitude;

        if (magnitudeDiff == 0f) {  // exactly reached our point
            ObjectToTranslate.localPosition = targetPoint;
            return (true, 0f);
        }
        else if (magnitudeDiff <= 0f) {  // reached our point and need to go beyong
            ObjectToTranslate.localPosition = targetPoint;
            return (true, dist < 0f ? dist - magnitudeDiff : dist + magnitudeDiff);
        }
        else {  // won't go beyond our target
            ObjectToTranslate.localPosition += step;
            return (false, 0f);
        }
    }

}
