using UnityEngine;

public class ContactPointDetectionAndMovement : MonoBehaviour {

    /* Attach gameObject */
    void OnCollisionEnter(Collision collision) {
        if (collision.gameObject.GetComponent<ContactPointTranslation>() != null) {
            ContactPointTranslation translation = collision.gameObject.GetComponent<ContactPointTranslation>();
            translation.enabled = true;
            GameObject AttachmentPoint = new();
            AttachmentPoint.transform.position = collision.gameObject.transform.position;
            translation.ContactPoint = AttachmentPoint.transform;
            AttachmentPoint.transform.SetParent(gameObject.transform);
            translation.TranslationStart();
        }
        if (collision.gameObject.GetComponent<ContactPointRotation>() != null) {
            ContactPointRotation rotation = collision.gameObject.GetComponent<ContactPointRotation>();
            rotation.enabled = true;
            rotation.ObjectTransform = gameObject.transform;
            rotation.RotationStart();
        }
    }

    /* Detach gameObject */
    void OnCollisionExit(Collision collision) {
        if (collision.gameObject.GetComponent<ContactPointTranslation>() != null) {
            ContactPointTranslation translation = collision.gameObject.GetComponent<ContactPointTranslation>();
            if (translation.ContactPoint) {
                Destroy(translation.ContactPoint.gameObject);
                translation.enabled = false;
            }
        }
        if (collision.gameObject.GetComponent<ContactPointRotation>() != null) {
            ContactPointRotation rotation = collision.gameObject.GetComponent<ContactPointRotation>();
            rotation.enabled = false;
            rotation.ObjectTransform = null;
        }
    }
}
