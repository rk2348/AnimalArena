using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("プレイヤー設定")]
    [Tooltip("1ならWASD操作、2なら矢印キー操作")]
    public int playerId = 1;

    [Header("速さ設定")]
    public float moveSpeed = 5f;
    public float rotateSpeed = 10f;

    [Header("その他の処理")]
    public float grabRange = 2f;
    public Transform holdPosition;
    public float throwForce = 15f; //アイテムを投げる力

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
        float moveX = 0f;
        float moveZ = 0f;

        // --- プレイヤーごとの操作切り替え ---
        if (playerId == 1)
        {
            // Player 1 (WASD)
            if (Input.GetKey(KeyCode.D)) moveX += 1f;
            if (Input.GetKey(KeyCode.A)) moveX -= 1f;
            if (Input.GetKey(KeyCode.W)) moveZ += 1f;
            if (Input.GetKey(KeyCode.S)) moveZ -= 1f;

            if (Input.GetKeyDown(KeyCode.Space)) HandleAction();
            if (Input.GetKeyDown(KeyCode.E)) DropItem();
        }
        else if (playerId == 2)
        {
            // Player 2 (矢印キー)
            if (Input.GetKey(KeyCode.RightArrow)) moveX += 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) moveX -= 1f;
            if (Input.GetKey(KeyCode.UpArrow)) moveZ += 1f;
            if (Input.GetKey(KeyCode.DownArrow)) moveZ -= 1f;

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) HandleAction();
            if (Input.GetKeyDown(KeyCode.RightShift)) DropItem();
        }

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

        // アイテム位置同期 (親子関係がなくてもここで常に追従します)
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

    void HandleAction()
    {
        if (carriedItem == null) TryGrabItem();
        else ThrowItem();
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

                Collider itemCol = carriedItem.GetComponent<Collider>();
                if (itemCol != null) itemCol.enabled = false;

                // 【追加】拾った瞬間に投げられ状態をリセットする
                ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
                if (itemCtrl != null) itemCtrl.isThrown = false;

                break;
            }
        }
    }

    void ThrowItem()
    {
        if (carriedItem == null) return;

        Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.isKinematic = false;
            itemRb.linearVelocity = Vector3.zero;
            itemRb.AddForce(transform.forward * throwForce, ForceMode.Impulse);
        }

        Collider itemCol = carriedItem.GetComponent<Collider>();
        if (itemCol != null) itemCol.enabled = true;

        // 【追加】投げた状態にする（自分を投げた人として登録）
        ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
        if (itemCtrl != null)
        {
            itemCtrl.isThrown = true;
            itemCtrl.throwerId = this.playerId;
        }

        carriedItem = null;
    }

    void DropItem()
    {
        if (carriedItem == null) return;

        Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
        if (itemRb != null)
        {
            itemRb.isKinematic = false;
        }

        Collider itemCol = carriedItem.GetComponent<Collider>();
        if (itemCol != null) itemCol.enabled = true;

        // 【追加】置いた場合は投げられ状態をリセットする
        ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
        if (itemCtrl != null) itemCtrl.isThrown = false;

        carriedItem = null;
    }
}