using UnityEngine;
using System.Collections;

public class TransformItemController : MonoBehaviour
{
    [Header("Transformation Settings")]
    [Tooltip("変化させる別のPrefab")]
    public GameObject transformPrefab;
    [Tooltip("元の姿に戻るまでの時間（秒）")]
    public float transformDuration = 5.0f;
    [Tooltip("当たった時に鳴らすSE")]
    public AudioClip hitSE;

    [Header("Item Settings")]
    public Generator generator;

    [HideInInspector] public bool isThrown = false;
    [HideInInspector] public int throwerId = 0;
    [HideInInspector] public Vector3 initialPosition;

    private float delete = 15.0f;
    private float delta = 0;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        isThrown = false;
        throwerId = 0;
        delta = 0f;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.constraints = RigidbodyConstraints.None;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // 木に当たった時の処理[cite: 1]
        if (collision.gameObject.CompareTag("Tree"))
        {
            if (rb != null)
            {
                rb.angularVelocity = Vector3.zero;
                rb.isKinematic = true;
            }
            isThrown = false;
            return;
        }

        if (!isThrown) return;

        // 相手の「Player」タグを検知する（子オブジェクトに当たった場合も考慮して root も確認）
        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            // PlayerControllerを取得（ルートオブジェクトにある場合も考慮）
            PlayerController hitPlayer = collision.gameObject.GetComponentInParent<PlayerController>();

            // 投げた本人以外に当たった場合[cite: 1]
            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                // SEの再生
                if (hitSE != null)
                {
                    AudioSource.PlayClipAtPoint(hitSE, transform.position);
                }

                // スコアの加算処理（GameManagerが存在する場合）[cite: 1]
                if (GameManager.instance != null)
                {
                    GameManager.instance.AddScore(hitPlayer.playerId, 10);
                }

                // 相手プレイヤー上で変化コルーチンを実行
                hitPlayer.StartCoroutine(TransformPlayerRoutine(hitPlayer));

                // アイテム自身はジェネレーターに返却して消滅させる[cite: 1]
                if (generator != null) generator.ReleaseObject(gameObject);
                else Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Untagged") || collision.gameObject.CompareTag("Ground"))
        {
            // 地面などに当たった場合は投げ判定をリセット[cite: 1]
            isThrown = false;
        }
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        // 一定時間経過、または画面外（下に落下）で消滅[cite: 1]
        if (this.delta > this.delete || transform.position.y < -10f)
        {
            if (generator != null) generator.ReleaseObject(gameObject);
            else Destroy(gameObject);
        }
    }

    // プレイヤーの姿を一定時間変えるコルーチン
    private IEnumerator TransformPlayerRoutine(PlayerController targetPlayer)
    {
        // 既に変化中の場合は重複実行を防ぐ
        if (targetPlayer.transform.Find("TransformedDummy") != null) yield break;

        // 1. 相手の操作やアニメーションを一時停止
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null) targetRb.linearVelocity = Vector3.zero;

        // 2. 元のモデル（Renderer）を非表示にする
        Renderer[] originalRenderers = targetPlayer.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in originalRenderers)
        {
            r.enabled = false;
        }

        // 3. 指定した別のPrefabを生成し、対象プレイヤーの子オブジェクトにする
        GameObject dummyObj = null;
        if (transformPrefab != null)
        {
            dummyObj = Instantiate(transformPrefab, targetPlayer.transform.position, targetPlayer.transform.rotation);
            dummyObj.name = "TransformedDummy"; // 重複防止用の名前
            dummyObj.transform.SetParent(targetPlayer.transform);
        }

        // 4. 一定時間待つ
        yield return new WaitForSeconds(transformDuration);

        // 5. 元に戻す処理
        if (dummyObj != null) Destroy(dummyObj);

        foreach (Renderer r in originalRenderers)
        {
            // オブジェクトが破棄されていなければ再表示
            if (r != null) r.enabled = true;
        }

        // 操作を再開
        if (targetPlayer != null) targetPlayer.enabled = true;
    }
}