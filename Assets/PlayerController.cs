using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    /*public GameObject ballPrefab; // ����
    private GameObject heldObject;*/
    //public Vector3 movingDirecion;
    //public float speedMagnification =10f;
    public float moveSpeed = 5f;
    public float grabRange = 2f;
    public Transform holdPosition;
    public Rigidbody rb;
    private Vector3 movement;
    private GameObject carriedItem;
    public float throwForce = 10f;
    public float rotateSpeed = 10f;
    //public Vector3 movingVelocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (holdPosition == null)
        {
            holdPosition = this.transform;
        }
    }

    /*void GrebObject()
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
    }*/

    /*void ThrowObject()
    {
        Rigidbody rb = heldObject.GetComponent<Rigidbody>();

        heldObject.transform.SetParent(null);

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = transform.forward * 10f;
        }

        heldObject = null;
    }*/

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        movement = new Vector3(moveX, 0f, moveZ).normalized;
        //movingDirecion = new Vector3(x, 0, z);
        //movingDirecion.Normalize();
        //movingVelocity = movingDirecion * speedMagnification;

        /*if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (heldObject == null)
            {
                GrebObject();
            }
            else
            {
                ThrowObject();
            }
        }*/
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (carriedItem == null)
            {
                TryGrabItem(); // 何も持っていなければ持つ
            }
            else
            {
                ThrowItem();    // すでに持っていれば離す
            }
        }
        if (carriedItem != null)
        {
            carriedItem.transform.position = holdPosition.position;
            carriedItem.transform.rotation = holdPosition.rotation;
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

            // 一度速度をリセット
            itemRb.linearVelocity = Vector3.zero;
            itemRb.angularVelocity = Vector3.zero;

            // プレイヤーの向いている方向へ投げる
            itemRb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        }

        carriedItem = null;
    }

    void FixedUpdate()
    {
        //if (jumpNow == true) return;
        //rb.linearVelocity = new Vector3(movingVelocity.x,rb.linearVelocity.y,movingVelocity.z);
        rb.linearVelocity = new Vector3(
                movement.x * moveSpeed,
                rb.linearVelocity.y,
                movement.z * moveSpeed
            );
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotateSpeed * Time.fixedDeltaTime
            );
        }
    }

    // アイテムを探して持ち上げる処理
    void TryGrabItem()
    {
        // 周辺にある全てのコライダーを取得
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, grabRange);

        foreach (var hitCollider in hitColliders)
        {
            // タグが "Item" のオブジェクトを探す
            if (hitCollider.CompareTag("Item"))
            {
                carriedItem = hitCollider.gameObject;

                // アイテムの物理演算を一時的にオフにする（ぶるぶる震えたり落ちたりするのを防ぐ）
                Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
                if (itemRb != null)
                {
                    itemRb.isKinematic = true;
                }

                // プレイヤーの子要素にして、指定の位置に固定する
                carriedItem.transform.SetParent(holdPosition);
                carriedItem.transform.localPosition = Vector3.zero; // holdPositionの真ん中にリセット
                carriedItem.transform.localRotation = Quaternion.identity;

                break; // 1つ持ったらループを抜ける
            }
        }
    }

    // アイテムを離す処理
    void DropItem()
    {
        if (carriedItem == null) return;

        // 親子関係を解除する
        carriedItem.transform.SetParent(null);

        // 物理演算を元に戻す
        Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.isKinematic = false;
            // 少し前方に放り投げたい場合は、ここに力を加えるコードを足せます
        }

        carriedItem = null;
    }

    // インスペクターやシーンビューで拾える範囲（円）を視覚化する
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, grabRange);
    }
}
