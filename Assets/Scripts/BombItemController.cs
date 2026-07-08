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

    [Tooltip("爆発時のエフェクトPrefab（任意）")]
    public GameObject explosionEffect;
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

        // 地面、またはプレイヤーに当たった時に爆発[cite: 1]
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Untagged") ||
            collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            Explode();
        }
    }

    void Explode()
    {
        // SEとエフェクトの再生
        if (explosionSE != null) AudioSource.PlayClipAtPoint(explosionSE, transform.position);
        if (explosionEffect != null) Instantiate(explosionEffect, transform.position, Quaternion.identity);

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
                    // GameManagerのAddScoreは引数に「ダメージを受けた側のID」を渡すと、相手側にスコアが入る仕様[cite: 1]
                    if (GameManager.instance != null)
                    {
                        GameManager.instance.AddScore(hitPlayer.playerId, bombScore);
                    }

                    // 相手を一定時間動けなくするコルーチンを実行
                    hitPlayer.StartCoroutine(FreezePlayerRoutine(hitPlayer));
                }
            }
        }

        // アイテム自身を消滅（プールへ返却）[cite: 1]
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
        // 操作とアニメーションを一時停止
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null) targetRb.linearVelocity = Vector3.zero;

        // 指定時間（freezeDuration）待機
        yield return new WaitForSeconds(freezeDuration);

        // 操作を再開
        if (targetPlayer != null) targetPlayer.enabled = true;
    }

    // Unityエディタ上で爆発範囲を視覚的に確認するための処理
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, explosionRadius);
    }
}