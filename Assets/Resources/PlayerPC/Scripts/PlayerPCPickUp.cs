using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerPCPickUp : MonoBehaviour
{
    [Header("Pick Up settings")]
    [SerializeField] private float PickUpRadius = 1f;
    [SerializeField] private LayerMask PickUpMasks;
    [SerializeField] private Transform PickUpPoint;

    private Transform _originalParent;
    private Transform _pickedUpObject;

    void Update()
    {
        if (Input.GetButtonDown("PickUp") && _pickedUpObject == null) {
            var colliders = Physics.OverlapSphere(gameObject.transform.position, PickUpRadius, PickUpMasks);
            var obj = colliders.FirstOrDefault(c => c.GetComponent<Rigidbody>() != null);
            if (obj != null) {
                _pickedUpObject = colliders[0].transform;
                _originalParent = _pickedUpObject.parent;
                _pickedUpObject.SetParent(PickUpPoint);
                _pickedUpObject.position = PickUpPoint.position;
                _pickedUpObject.GetComponent<Rigidbody>().isKinematic = true;
            }
            
        } else if (Input.GetButtonUp("PickUp") && _pickedUpObject != null) {
            _pickedUpObject.SetParent(_originalParent);
            _pickedUpObject.GetComponent<Rigidbody>().isKinematic = false;
            _pickedUpObject = null;
        }
    }
}
