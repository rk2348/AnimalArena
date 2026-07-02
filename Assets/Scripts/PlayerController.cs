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

    // --- 【追加】アニメーター ---
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // キャラクターのモデルが子オブジェクトにある場合も考慮して取得します
        anim = GetComponentInChildren<Animator>();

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

        // --- 【追加】アニメーションの更新 ---
        if (anim != null)
        {
            // 移動入力があるかどうか（少しでも入力があれば true になる）
            bool isMoving = movement.sqrMagnitude > 0.01f;
            anim.SetBool("isRunning", isMoving);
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
        Vector3 velocity = movement * moveSpeed;

        // --- 【Z軸の制限】境界を越えようとする「速度」をキャンセル ---
        if (playerId == 1 && transform.position.z >= 0f && velocity.z > 0f)
        {
            velocity.z = 0f; // Player1が z=0 にいて、さらに奥(プラス方向)へ行こうとしたら止める
        }
        else if (playerId == 2 && transform.position.z <= 0f && velocity.z < 0f)
        {
            velocity.z = 0f; // Player2が z=0 にいて、さらに手前(マイナス方向)へ行こうとしたら止める
        }

        // 移動の適用
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // プレイヤーの回転
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.fixedDeltaTime);
        }
    }

    // --- 【Z軸の制限】物理演算後に位置を強制的に補正 ---
    void LateUpdate()
    {
        Vector3 pos = transform.position;

        if (playerId == 1 && pos.z > 0f)
        {
            pos.z = 0f;
            transform.position = pos;
        }
        else if (playerId == 2 && pos.z < 0f)
        {
            pos.z = 0f;
            transform.position = pos;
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

        ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
        if (itemCtrl != null) itemCtrl.isThrown = false;

        carriedItem = null;
    }
}