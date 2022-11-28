using UnityEngine;

/* Used to "attach" this gameObject to another on a contact point and translate it */
public class ContactPointTranslation : MonoBehaviour {

    [field: SerializeField] public Transform ContactPoint { get; set; }

    private Vector3 _lastPosition;

    public void TranslationStart() {
        _lastPosition = ContactPoint.position;
    }

    void Update() {
        Vector3 translate = ContactPoint.position - _lastPosition;
        gameObject.transform.Translate(translate, Space.World);
        _lastPosition = ContactPoint.position;
    }

    /*
    //private List<Transform> Children;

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
    }*/

}
