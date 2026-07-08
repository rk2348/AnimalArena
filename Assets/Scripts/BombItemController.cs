using UnityEngine;
using System.Collections;

public class BombItemController : MonoBehaviour
{
    [Header("Bomb Settings")]
    [Tooltip("爆発の範囲（半径）")]
    public float explosionRadius = 5.0f;
    [Tooltip("相手を動けなくする時間（秒）")]
    public float freezeDuration = 3.0f;
    [Tooltip("獲得できるスコア")]
    public int bombScore = 30;

    [Tooltip("爆発時の赤色半透明スフィアPrefab（必須）")]
    public GameObject explosionSpherePrefab;

    [Tooltip("スフィアが拡大する速度")]
    public float sphereExpansionSpeed = 5.0f;

    [Tooltip("爆発時のSE（任意）")]
    public AudioClip explosionSE;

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
        // 木に当たった時の処理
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

        // 地面に当たった時に爆発
        if (collision.gameObject.CompareTag("Ground"))
        {
            Explode();
        }
    }

    void Explode()
    {
        // SEの再生
        if (explosionSE != null) AudioSource.PlayClipAtPoint(explosionSE, transform.position);

        if (explosionSpherePrefab != null)
        {
            GameObject sphere = Instantiate(explosionSpherePrefab, transform.position, Quaternion.identity);

            // --- 変更点1: プレイヤー等に物理的にぶつかって拡大が止まらないよう、コライダーを削除 ---
            Collider sphereCol = sphere.GetComponent<Collider>();
            if (sphereCol != null) Destroy(sphereCol);

            // --- 変更点2: ボム消滅後も処理が続くよう、専用スクリプトをアタッチして拡大させる ---
            ExplosionSphereBehavior behavior = sphere.AddComponent<ExplosionSphereBehavior>();
            behavior.Initialize(explosionRadius * 2f, sphereExpansionSpeed);
        }
        else
        {
            Debug.LogError("explosionSpherePrefab が設定されていません。");
        }

        // 爆発範囲内のオブジェクトを取得
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hitCollider in hitColliders)
        {
            // Playerタグを持つオブジェクトを検知
            if (hitCollider.CompareTag("Player") || hitCollider.transform.root.CompareTag("Player"))
            {
                PlayerController hitPlayer = hitCollider.GetComponentInParent<PlayerController>();

                // 投げた本人以外が範囲にいた場合
                if (hitPlayer != null && hitPlayer.playerId != throwerId)
                {
                    if (GameManager.instance != null)
                    {
                        GameManager.instance.AddScore(hitPlayer.playerId, bombScore);
                    }

                    // 相手を一定時間動けなくするコルーチンを実行
                    hitPlayer.StartCoroutine(FreezePlayerRoutine(hitPlayer));
                }
            }
        }

        // アイテム自身を消滅（プールへ返却）
        if (generator != null) generator.ReleaseObject(gameObject);
        else Destroy(gameObject);
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.delete || transform.position.y < -10f)
        {
            if (generator != null) generator.ReleaseObject(gameObject);
            else Destroy(gameObject);
        }
    }

    // プレイヤーを一定時間停止させるコルーチン
    private IEnumerator FreezePlayerRoutine(PlayerController targetPlayer)
    {
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null) targetRb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(freezeDuration);

        if (targetPlayer != null) targetPlayer.enabled = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, explosionRadius);
    }
}

// =====================================================================
// 追加: スフィア自身で拡大と消滅を管理する専用クラス（このファイル内にそのまま記述してOKです）
// =====================================================================
public class ExplosionSphereBehavior : MonoBehaviour
{
    private float targetScaleValue;
    private float expansionSpeed;

    public void Initialize(float targetScale, float speed)
    {
        targetScaleValue = targetScale;
        expansionSpeed = speed;
        StartCoroutine(ExpandRoutine());
    }

    private IEnumerator ExpandRoutine()
    {
        Vector3 initialScale = Vector3.zero;
        Vector3 targetScale = new Vector3(targetScaleValue, targetScaleValue, targetScaleValue);
        float currentScale = 0f;

        Renderer sphereRenderer = GetComponent<Renderer>();
        if (sphereRenderer == null) yield break;

        Color sphereColor = sphereRenderer.material.color;

        while (currentScale < targetScaleValue)
        {
            currentScale += expansionSpeed * Time.deltaTime;
            float progress = currentScale / targetScaleValue;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, progress);

            // 拡大に合わせてアルファ値を下げる（フェードアウト）
            float currentAlpha = Mathf.Lerp(sphereColor.a, 0f, progress);
            sphereRenderer.material.color = new Color(sphereColor.r, sphereColor.g, sphereColor.b, currentAlpha);

            yield return null;
        }

        // 拡大終了後、スフィアを破棄
        Destroy(gameObject);
    }
}