using UnityEngine;

public abstract class AbstractEffect : MonoBehaviour {

    public AbstractEffectResult Apply() {
        return Apply(AbstractEffectParams.Empty);
    }

    public abstract AbstractEffectResult Apply(AbstractEffectParams parameters);

}
