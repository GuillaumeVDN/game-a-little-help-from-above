using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HierarchyRoot : MonoBehaviour {

    public void AddChild(GameObject obj) {
        obj.AddComponent<HierarchyElement>();
        obj.GetComponent<HierarchyElement>().OriginalParent = obj.transform.parent;
        obj.transform.SetParent(gameObject.transform);
    }

    public void RemoveChild(GameObject obj) {
        obj.transform.SetParent(obj.GetComponent<HierarchyElement>().OriginalParent);
        Destroy(obj.GetComponent<HierarchyElement>());
    }

    private void OnCollisionEnter(Collision collision) {
        AddChild(collision.gameObject);
    }

    private void OnCollisionExit(Collision collision) {
        RemoveChild(collision.gameObject);
    }

    public bool IsChild(GameObject obj) {
        return obj.transform.IsChildOf(gameObject.transform);
    }
}
