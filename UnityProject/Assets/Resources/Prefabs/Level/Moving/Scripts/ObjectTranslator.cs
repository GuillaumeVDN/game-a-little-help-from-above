using UnityEngine;

public class ObjectTranslator : MonoBehaviour {

    [SerializeField] private GameObject ObjectToTranslate;
    [SerializeField] private Transform StartPoint;
    [SerializeField] private Transform EndPoint;
    [SerializeField] private MovementOutput MovementOutput;
    [SerializeField] private float Gain = 1;
    [SerializeField] private RotationAxis TranslationAxis;
    [SerializeField] private bool InfiniteMovement = true;
    [SerializeField] private bool PositiveMovement = true;

    private Vector3 _startPosition;
    private Vector3 _endPosition;
    private float _translateSpeed;
    private float _directionMultiplier = 1;
    private float _absoluteDirectionMultilpier = 1;

    void Start() {
        if (StartPoint == null) {
            _startPosition = Vector3.negativeInfinity;
        } else {
            _startPosition = StartPoint.transform.position;
        }
        if (EndPoint == null) {
            _endPosition = Vector3.positiveInfinity;
        } else {
            _endPosition = EndPoint.transform.position;
        }
        if (StartPoint != null && EndPoint != null) {
            _translateSpeed = Vector3.Distance(_startPosition, _endPosition);
        } else {
            _translateSpeed = 2.5f;
        }
        if(!PositiveMovement) {
            _absoluteDirectionMultilpier = -1;
        }
    }

    void Update() {
        float increment = MovementOutput.Step * _translateSpeed * Gain * _directionMultiplier * _absoluteDirectionMultilpier;
        switch (TranslationAxis) {
            case RotationAxis.XAxis:
                if (ObjectToTranslate.transform.position.x + increment > _startPosition.x && ObjectToTranslate.transform.position.x + increment < _endPosition.x) {
                    ObjectToTranslate.transform.Translate(new Vector3(increment, 0, 0), Space.World);
                } else if (InfiniteMovement) { _directionMultiplier *= -1; }
                break;
            case RotationAxis.YAxis:
                if (ObjectToTranslate.transform.position.y + increment > _startPosition.y && ObjectToTranslate.transform.position.y + increment < _endPosition.y) {
                    ObjectToTranslate.transform.Translate(new Vector3(0, increment, 0), Space.World);
                } else if (InfiniteMovement) { _directionMultiplier *= -1; }
                break;
            default: //Z axis
                if (ObjectToTranslate.transform.position.z + increment > _startPosition.z && ObjectToTranslate.transform.position.z + increment < _endPosition.z) {
                    ObjectToTranslate.transform.Translate(new Vector3(0, 0, increment), Space.World);
                } else if (InfiniteMovement) { _directionMultiplier *= -1; }
                break;
        }
    }

}
