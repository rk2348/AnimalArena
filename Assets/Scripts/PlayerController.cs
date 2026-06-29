using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("速さ設定")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 10f;

    [Header("その他の処理")]
    public float grabRange = 2f;
    public Transform holdPosition;
    public float throwForce = 10f;

    private Rigidbody rb;
    private Vector3 movement;
    private GameObject carriedItem;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        if (holdPosition == null)
        {
            holdPosition = this.transform;
        }
    }

    void Update()
    {
        // 1. キー入力の取得
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // カメラ視点の移動計算
        if (Camera.main != null)
        {
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            movement = (camForward * moveZ + camRight * moveX).normalized;
        }
        else
        {
            movement = new Vector3(moveX, 0f, moveZ).normalized;
        }

        // スペースキー：掴む、または投げる
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (carriedItem == null)
            {
                TryGrabItem();
            }
            else
            {
                ThrowItem();
            }
        }

        // Eキー：置く
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (carriedItem != null)
            {
                DropItem();
            }
        }

        // アイテム位置同期
        if (carriedItem != null)
        {
            carriedItem.transform.position = holdPosition.position;
            carriedItem.transform.rotation = holdPosition.rotation;
        }
    }

    void FixedUpdate()
    {
        // 移動の適用
        Vector3 velocity = movement * moveSpeed;
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // プレイヤーの回転
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.fixedDeltaTime);
        }
    }

    void TryGrabItem()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, grabRange);
        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Item"))
            {
                carriedItem = hitCollider.gameObject;
                Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
                if (itemRb != null) itemRb.isKinematic = true;

                carriedItem.transform.SetParent(holdPosition);
                carriedItem.transform.localPosition = Vector3.zero;
                carriedItem.transform.localRotation = Quaternion.identity;
                break;
            }
        }
    }

    void ThrowItem()
    {
        if (carriedItem == null) return;

        carriedItem.transform.SetParent(null);
        Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.isKinematic = false;
            itemRb.linearVelocity = Vector3.zero;
            itemRb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        }
        carriedItem = null;
    }

    void DropItem()
    {
        if (carriedItem == null) return;

        carriedItem.transform.SetParent(null);
        Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.isKinematic = false;
        }
        carriedItem = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, grabRange);
    }
}