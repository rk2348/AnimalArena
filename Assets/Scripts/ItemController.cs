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
        Collider col = GetComponent<Collider>();        

        isThrown = false;
        throwerId = 0;
        delta = 0f;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isThrown) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponent<PlayerController>();

            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                // ヒット時にPrefabを生成してMaterialを変更する処理
                if (hitPrefab != null)
                {
                    // 衝突地点のx, zを使用し、y座標を0.99に固定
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
        // 木に乗った時の処理を追加（タグが "Tree" であることを想定）
        else if (collision.gameObject.CompareTag("Tree"))
        {
            Debug.Log($"ぶつかった相手: {collision.gameObject.name}, Tag: {collision.gameObject.tag}, isThrown: {isThrown}");
            isThrown = false;
            if (rb != null)
            {
                // X軸とZ軸の位置(Position)および回転(Rotation)を固定して滑り落ちるのを防ぐ
                rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ |
                                 RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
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