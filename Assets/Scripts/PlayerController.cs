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

    [Header("移動範囲の制限")]
    [Tooltip("Player1のZ軸の最小値（手前の壁）")]
    public float player1MinZ = -8f;
    [Tooltip("Player2のZ軸の最大値（奥の壁）")]
    public float player2MaxZ = 8f;
    [Tooltip("X軸の最小値（左の壁）")]
    public float minX = -2.15f;
    [Tooltip("X軸の最大値（右の壁）")]
    public float maxX = 2.15f;

    [Header("その他の処理")]
    public Transform holdPosition;

    // --- 投げる力の設定 ---
    [Tooltip("前方に投げる力")]
    public float throwForce = 15f;
    [Tooltip("上に投げる力（放物線を描くため）")]
    public float throwUpForce = 5f;

    [Header("アイテム取得判定の設定")]
    [Tooltip("判定エリアの中心をプレイヤーからどれくらいずらすか (X:左右, Y:上下, Z:前後)")]
    public Vector3 grabBoxOffset = new Vector3(0f, 0f, 1.5f);
    [Tooltip("判定エリアのサイズ (X:横幅, Y:高さ, Z:奥行き)")]
    public Vector3 grabBoxSize = new Vector3(2f, 4f, 2f);

    private Rigidbody rb;
    private Vector3 movement;
    private GameObject carriedItem;

    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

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

        // --- アニメーションの更新 ---
        if (anim != null)
        {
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
        if (playerId == 1)
        {
            if (transform.position.z >= 0f && velocity.z > 0f) velocity.z = 0f;
            if (transform.position.z <= player1MinZ && velocity.z < 0f) velocity.z = 0f;
        }
        else if (playerId == 2)
        {
            if (transform.position.z <= 0f && velocity.z < 0f) velocity.z = 0f;
            if (transform.position.z >= player2MaxZ && velocity.z > 0f) velocity.z = 0f;
        }

        // --- 【X軸の制限】境界を越えようとする「速度」をキャンセル ---
        if (transform.position.x <= minX && velocity.x < 0f) velocity.x = 0f;
        if (transform.position.x >= maxX && velocity.x > 0f) velocity.x = 0f;

        // 移動の適用
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        // プレイヤーの回転
        if (movement != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed * Time.fixedDeltaTime);
        }
    }

    void LateUpdate()
    {
        Vector3 pos = transform.position;

        // --- 【Z軸の制限】物理演算後に位置を強制的に補正 ---
        if (playerId == 1)
        {
            pos.z = Mathf.Clamp(pos.z, player1MinZ, 0f);
        }
        else if (playerId == 2)
        {
            pos.z = Mathf.Clamp(pos.z, 0f, player2MaxZ);
        }

        // --- 【X軸の制限】物理演算後に位置を強制的に補正 ---
        pos.x = Mathf.Clamp(pos.x, minX, maxX);

        transform.position = pos;
    }

    void HandleAction()
    {
        if (carriedItem == null) TryGrabItem();
        else ThrowItem();
    }

    void TryGrabItem()
    {
        Vector3 boxCenter = transform.position + (transform.rotation * grabBoxOffset);

        Collider[] hitColliders = Physics.OverlapBox(boxCenter, grabBoxSize / 2f, transform.rotation);

        GameObject closestItem = null;
        float minDistance = float.MaxValue;

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Item"))
            {
                float distance = Vector3.Distance(transform.position, hitCollider.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestItem = hitCollider.gameObject;
                }
            }
        }

        if (closestItem != null)
        {
            carriedItem = closestItem;
            Rigidbody itemRb = carriedItem.GetComponent<Rigidbody>();
            if (itemRb != null) itemRb.isKinematic = true;

            Collider itemCol = carriedItem.GetComponent<Collider>();
            if (itemCol != null) itemCol.enabled = false;

            ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
            if (itemCtrl != null) itemCtrl.isThrown = false;

            // ▼ 追加：卵を拾ったときもisThrownをリセット
            EggItemController eggItemCtrl = carriedItem.GetComponent<EggItemController>();
            if (eggItemCtrl != null) eggItemCtrl.isThrown = false;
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

            // --- 前方向と上方向の力のベース値を設定 ---
            float currentThrowForce = throwForce;
            float currentThrowUpForce = throwUpForce;

            // BombItemControllerがアタッチされていれば爆弾とみなす
            if (carriedItem.GetComponent<BombItemController>() != null)
            {
                currentThrowUpForce *= 1.0f; // 爆弾の時は高めの放物線にする
                currentThrowForce *= 0.5f;   // 爆弾の時だけ前への力を弱くする
            }

            // 調整された力を使って投げる方向を計算
            Vector3 throwDirection = (transform.forward * currentThrowForce) + (Vector3.up * currentThrowUpForce);
            itemRb.AddForce(throwDirection, ForceMode.Impulse);
        }

        Collider itemCol = carriedItem.GetComponent<Collider>();
        if (itemCol != null) itemCol.enabled = true;

        // --- 各アイテムコントローラーに投げた情報を伝える ---
        ItemController itemCtrl = carriedItem.GetComponent<ItemController>();
        if (itemCtrl != null)
        {
            itemCtrl.isThrown = true;
            itemCtrl.throwerId = this.playerId;
        }

        TransformItemController transformItemCtrl = carriedItem.GetComponent<TransformItemController>();
        if (transformItemCtrl != null)
        {
            transformItemCtrl.isThrown = true;
            transformItemCtrl.throwerId = this.playerId;
        }

        BombItemController bombItemCtrl = carriedItem.GetComponent<BombItemController>();
        if (bombItemCtrl != null)
        {
            bombItemCtrl.isThrown = true;
            bombItemCtrl.throwerId = this.playerId;
        }

        // ▼ 追加：卵の処理
        EggItemController eggItemCtrl = carriedItem.GetComponent<EggItemController>();
        if (eggItemCtrl != null)
        {
            eggItemCtrl.isThrown = true;
            eggItemCtrl.throwerId = this.playerId;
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

        // ▼ 追加：卵を置いたときはisThrownをfalseにする（当たり判定を無効化）
        EggItemController eggItemCtrl = carriedItem.GetComponent<EggItemController>();
        if (eggItemCtrl != null) eggItemCtrl.isThrown = false;

        carriedItem = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);

        Vector3 boxCenter = transform.position + (transform.rotation * grabBoxOffset);

        Gizmos.matrix = Matrix4x4.TRS(boxCenter, transform.rotation, Vector3.one);
        Gizmos.DrawCube(Vector3.zero, grabBoxSize);
    }
}