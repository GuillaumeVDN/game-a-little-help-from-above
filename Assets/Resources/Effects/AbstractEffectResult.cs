using System;
using UnityEngine;

public struct AbstractEffectResult {

    public static readonly AbstractEffectResult Empty = new AbstractEffectResult();

    public readonly GameObject ResultObject;

    public AbstractEffectResult(
        GameObject resultObject = null
        ) : this() {
        ResultObject = resultObject;
    }

}
