using System.Collections.Generic;
using UnityEngine;

public class VRHandCollisionListener : MonoBehaviour {

    public delegate void CollisionAction(GameObject @object);
    public event CollisionAction OnCollisionEnter;
    public event CollisionAction OnCollisionExit;

    public Dictionary<GameObject, HashSet<GameObject>> CollidingObjects = new();  // <object, [colliding spheres]>

    public void OnSphereCollisionEnter(GameObject sphere, GameObject obj) {
        var current = CollidingObjects.GetValueOrDefault(obj, null);
        if (current == null) {
            current = new();
            CollidingObjects[obj] = current;
        }
        if (current.Add(sphere)) {
            OnCollisionEnter(obj);
        }
    }

    public void OnSphereCollisionExit(GameObject sphere, GameObject obj) {
        var current = CollidingObjects.GetValueOrDefault(obj, null);
        if (current != null && current.Remove(sphere) && current.Count == 0) {
            CollidingObjects.Remove(obj);
            OnCollisionExit(obj);
        }
    }

}
