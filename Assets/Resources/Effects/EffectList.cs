using System;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;
using static AbstractEffect;

[Serializable]
public class EffectList {

    [SerializeField] private AbstractEffect[] Effects;
    [SerializeField] private bool Sequential = false;
    
    private bool _running = false;

    public void Apply(DoneCallback callback = null) {
        if (_running) return;
        _running = true;

        if (Sequential) {
            RunSequencial(0, callback);
        } else {
            RunConcurrent(callback);
        }
    }

    private void RunSequencial(int index, DoneCallback finalCallback = null) {
        if (index < Effects.Length) {
            Effects[index].Apply(result => {
                RunSequencial(index + 1, finalCallback);
            });
        } else {
            _running = false;
            finalCallback?.Invoke(Result.Empty);
        }
    }

    private void RunConcurrent(DoneCallback finalCallback = null) {
        List<AbstractEffect> remaining = new(Effects);
        foreach (var effect in Effects) {
            effect.Apply(result => {
                remaining.Remove(effect);
                if (remaining.Count == 0) {
                    _running = false;
                    finalCallback?.Invoke(Result.Empty);
                }
            });
        }
    }

    public void CancelActive() {
        if (_running) {
            Effects.ForEach(eff => eff.CancelActive());
            _running = false;
        }
    }

}
