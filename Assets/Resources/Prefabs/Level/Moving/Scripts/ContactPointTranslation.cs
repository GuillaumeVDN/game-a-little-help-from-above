using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ContactPointTranslation : MonoBehaviour {
    //Used to "attach" this gameObject to another on a contact point and translate it

    public Transform ContactPoint;

    private Vector3 LastPosition;

    private List<Transform> Children;

    public void TranslationStart() {
        LastPosition = ContactPoint.position;
    }

    void Update()
    {
        Vector3 translate = ContactPoint.position - LastPosition;
        gameObject.transform.Translate(translate, Space.World);
        LastPosition = ContactPoint.position;
    }
    /*
    //attach new object to same contact point
    void OnCollisionEnter(Collision collision) {
        if(!collision.gameObject.GetComponent<ContactPointTranslation>().enabled) {
            ContactPointTranslation translation = collision.gameObject.GetComponent<ContactPointTranslation>();
            translation.enabled = true;
            GameObject AttachmentPoint = new();
            AttachmentPoint.transform.position = collision.gameObject.transform.position;
            translation.ContactPoint = AttachmentPoint.transform;
            AttachmentPoint.transform.SetParent(gameObject.transform);
            translation.TranslationStart();
            Children.Add(collision.transform);
        }
    }

    //detach object
    void OnCollisionExit(Collision collision) {
        if (Children.Contains(collision.transform)) {
            Children.Remove(collision.transform);
            ContactPointTranslation translation = collision.gameObject.GetComponent<ContactPointTranslation>();
            translation.enabled = false;
            Destroy(translation.ContactPoint.gameObject);
        }
    }
    */
}
