using UnityEngine;

public abstract class AbstractEffect : MonoBehaviour {

    public abstract AbstractEffectResult Apply(AbstractEffectParams parameters);

}
