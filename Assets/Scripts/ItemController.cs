using UnityEngine;

public class ItemController : MonoBehaviour
{
    [Header("ヒット時の生成設定")]
    [Tooltip("当たった時に生成するPrefab")]
    public GameObject hitPrefab;
    [Tooltip("生成するPrefabに適用するMaterial")]
    public Material hitMaterial;

    [HideInInspector] public bool isThrown = false;
    [HideInInspector] public int throwerId = 0;
    [HideInInspector] public Vector3 initialPosition;

    public Generator generator;

    float delete = 15.0f;
    float delta = 0;
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        // プレイヤーがアイテムを持ったまま再利用（プーリング）された時のために、コライダーをオンに戻す
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.enabled = true;
        }

        isThrown = false;
        throwerId = 0;
        delta = 0f;

        // Rigidbodyの状態を完全にリセットする
        if (rb != null)
        {
            // 速度（linearVelocity）を操作する前に、必ず isKinematic を false に戻す！
            rb.isKinematic = false;

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 触れたものの「名前」と「タグ」をコンソールに表示する
        Debug.Log($"アイテムが衝突しました！ 名前: {collision.gameObject.name} / Tag: {collision.gameObject.tag}");

        // --- 【追加】TreeTagに触れたら位置を固定する ---
        if (collision.gameObject.CompareTag("Tree"))
        {
            if (rb != null)
            {
                // その場にピタッと止めるため、勢いをゼロにして物理演算をオフにする
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            isThrown = false; // 投げられた状態を解除
            return; // これ以上、他の当たり判定処理（プレイヤーや地面の判定）を行わない
        }

        if (!isThrown) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponent<PlayerController>();

            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                // ヒット時にPrefabを生成してMaterialを変更する処理
                if (hitPrefab != null)
                {
                    // 衝突地点のx, zを使用し、y座標を-0.99に固定
                    Vector3 spawnPos = new Vector3(collision.contacts[0].point.x, -0.99f, collision.contacts[0].point.z);

                    // X軸を270度回転させて生成
                    GameObject effect = Instantiate(hitPrefab, spawnPos, Quaternion.Euler(270f, 0f, 0f));

                    // Rendererを取得してMaterialを変更
                    Renderer renderer = effect.GetComponent<Renderer>();
                    if (renderer != null && hitMaterial != null)
                    {
                        renderer.material = hitMaterial;
                    }
                }

                if (GameManager.instance != null)
                {
                    GameManager.instance.AddScore(hitPlayer.playerId, 10);
                }

                generator.ReleaseObject(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Untagged") || collision.gameObject.CompareTag("Ground"))
        {
            isThrown = false;
        }
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.delete)
        {
            generator.ReleaseObject(gameObject);
        }
        if (transform.position.y < -10f)
        {
            generator.ReleaseObject(gameObject);
        }
    }
}