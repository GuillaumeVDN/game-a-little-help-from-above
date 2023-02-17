using System;
using System.Collections;
using System.Collections.Generic;
using TreeEditor;
using UnityEngine;

public class Jammer : MonoBehaviour
{
    private Animator _animator;
    private Transform _leftHand;
    private Transform _rightHand;
    private float _radius;

    private void Start() {
        _animator = GetComponent<Animator>();
        _radius = GetComponent<SphereCollider>().radius;
    }
    
    private void Update() {
        if (_leftHand && _rightHand) {
            if (Vector3.Distance(transform.position, _leftHand.position) < _radius ||                                   
                Vector3.Distance(transform.position, _rightHand.position) < _radius) {
                _animator.SetBool("IsActive", true);
            } else {
                _animator.SetBool("IsActive", false);
            }
        }
        if (!_leftHand) {
            _leftHand = GameObject.Find("LeftHand")?.transform;
        }
        if (!_rightHand) {
            _rightHand = GameObject.Find("RightHand")?.transform;
        }
    }

    private void OnDisable() {
        GetComponent<SphereCollider>().enabled = false;
        if(_animator)
            _animator.SetBool("IsOff", true);
    }

    private void OnEnable() {
        GetComponent<SphereCollider>().enabled = true;
        if(_animator)
            _animator.SetBool("IsOff", false); 
    }
}