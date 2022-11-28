using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HierarchyElement : MonoBehaviour {

    public Transform OriginalParent;

    private List<Transform> Children = new();

    private void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.GetComponent<HierarchyElement>() == null && collision.gameObject.GetComponent<HierarchyRoot>() == null) {
            AddChild(collision.gameObject);
        }
    }

    private void OnCollisionExit(Collision collision) {
        RemoveChild(collision.gameObject);
    }

    public void AddChild(GameObject obj) {
        obj.AddComponent<HierarchyElement>();
        obj.GetComponent<HierarchyElement>().OriginalParent = obj.transform.parent;
        obj.transform.SetParent(gameObject.transform);
        Children.Add(obj.transform);
    }

    public void RemoveChild(GameObject obj) {
        if (Children.Contains(obj.transform)) {
            Children.Remove(obj.transform);
            obj.transform.SetParent(obj.GetComponent<HierarchyElement>().OriginalParent);
            Debug.Log("Child destroyed");
            Destroy(obj.GetComponent<HierarchyElement>());
        }
    }

    public bool IsChild(GameObject obj) {
        return obj.transform.IsChildOf(gameObject.transform);
    }
}
