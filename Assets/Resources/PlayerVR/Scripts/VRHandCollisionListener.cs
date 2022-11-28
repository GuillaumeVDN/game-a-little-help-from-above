using System.Collections.Generic;
using UnityEngine;

public class VRHandCollisionListener : MonoBehaviour {

    public delegate void CollisionAction(GameObject @object);
    public event CollisionAction OnCollisionEnter;
    public event CollisionAction OnCollisionExit;

    private Dictionary<GameObject, HashSet<GameObject>> _collidingObjects = new();  // <object, [colliding spheres]>

    public void OnSphereCollisionEnter(GameObject sphere, GameObject obj) {
        var current = _collidingObjects.GetValueOrDefault(obj, null);
        if (current == null) {
            current = new();
            _collidingObjects[obj] = current;
        }
        if (current.Add(sphere)) {
            OnCollisionEnter(obj);
        }
    }

    public void OnSphereCollisionExit(GameObject sphere, GameObject obj) {
        var current = _collidingObjects.GetValueOrDefault(obj, null);
        if (current != null && current.Remove(sphere) && current.Count == 0) {
            _collidingObjects.Remove(obj);
            OnCollisionExit(obj);
        }
    }

}
