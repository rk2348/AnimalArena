using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public GameObject ballPrefab; // éùÇ¬ãÖ
    private GameObject heldObject;

    void GrebObject()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 2f);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Item"))
            {
                heldObject = hit.gameObject;

                heldObject.transform.SetParent(transform);
                heldObject.transform.localPosition = new Vector3(0, 0.5f, 1.0f);

                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = true;
                }

                break;
            }
        }
    }

    void ThrowObject()
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        heldObject.transform.SetParent(null);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = transform.forward * 10f;
        }

        heldObject = null;
    }

    void Update()
    {
        if (Keyboard.current.wKey.isPressed)
        {
            transform.Translate(-0.03f, 0, 0);
        }
        if (Keyboard.current.aKey.isPressed)
        {
            transform.Translate(0, 0, -0.03f);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            transform.Translate(0.03f, 0, 0);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.Translate(0, 0, 0.03f);
        }

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldObject == null)
            {
                GrebObject();
            }
            else
            {
                ThrowObject();
            }
        }
    }
}
