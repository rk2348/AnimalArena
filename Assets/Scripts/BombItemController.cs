using UnityEngine;
using System.Collections;
using System.Collections.Generic; // HashSetを使うために追加

public class BombItemController : MonoBehaviour
{
    [Header("Bomb Settings")]
    [Tooltip("爆発半径")]
    public float explosionRadius = 5.0f;
    [Tooltip("フリーズ時間")]
    public float freezeDuration = 3.0f;
    [Tooltip("爆発によるスコア")]
    public int bombScore = 30;
    [Tooltip("爆発エフェクトのPrefab")]
    public GameObject explosionSpherePrefab;
    [Tooltip("爆発球の拡大スピード")]
    public float sphereExpansionSpeed = 5.0f;
    [Tooltip("爆発音のSE")]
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

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer ren in renderers)
        {
            ren.enabled = true;
        }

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
        if (collision.gameObject.CompareTag("Tree"))
        {
            if (collision.contacts.Length > 0 && collision.contacts[0].normal.y > 0.5f)
            {
                if (rb != null)
                {
                    rb.angularVelocity = Vector3.zero;
                    rb.isKinematic = true;
                }
                isThrown = false;
            }
            return;
        }

        if (!isThrown) return;

        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Untagged"))
        {
            Explode();
        }
    }

    void Explode()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer ren in renderers)
        {
            ren.enabled = false;
        }

        // SE再生（2Dサウンド）
        if (explosionSE != null)
        {
            GameObject audioObj = new GameObject("ExplosionAudioTemp");
            AudioSource audioSource = audioObj.AddComponent<AudioSource>();
            audioSource.clip = explosionSE;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 1.0f;
            audioSource.Play();
            Destroy(audioObj, explosionSE.length);
        }
        else
        {
            Debug.LogWarning("explosionSE が設定されていません。Inspectorを確認してください。");
        }

        // エフェクトの生成と、当たり判定を行うための初期化
        if (explosionSpherePrefab != null)
        {
            GameObject sphere = Instantiate(explosionSpherePrefab, transform.position, Quaternion.identity);
            Collider sphereCol = sphere.GetComponent<Collider>();
            if (sphereCol != null) Destroy(sphereCol);

            ExplosionSphereBehavior behavior = sphere.AddComponent<ExplosionSphereBehavior>();

            // 修正箇所：エフェクト側に必要な情報（投げた人、スコア、停止時間）を渡す
            behavior.Initialize(explosionRadius * 2f, sphereExpansionSpeed, throwerId, bombScore, freezeDuration);
        }
        else
        {
            Debug.LogError("explosionSpherePrefab が設定されていません");
        }

        // ここにあった一瞬の当たり判定処理を削除し、エフェクト側（ExplosionSphereBehavior）に移行しました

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

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, explosionRadius);
    }
}

// =====================================================================
// =====================================================================
public class ExplosionSphereBehavior : MonoBehaviour
{
    private float targetScaleValue;
    private float expansionSpeed;

    // 追加した変数
    private int throwerId;
    private int bombScore;
    private float freezeDuration;
    private HashSet<PlayerController> hitPlayers = new HashSet<PlayerController>();

    public void Initialize(float targetScale, float speed, int throwerId, int score, float freezeTime)
    {
        targetScaleValue = targetScale;
        expansionSpeed = speed;
        this.throwerId = throwerId;
        this.bombScore = score;
        this.freezeDuration = freezeTime;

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
            // エフェクトを拡大
            currentScale += expansionSpeed * Time.deltaTime;
            float progress = currentScale / targetScaleValue;
            transform.localScale = Vector3.Lerp(initialScale, targetScale, progress);

            // アルファ値（透明度）を調整
            float currentAlpha = Mathf.Lerp(sphereColor.a, 0f, progress);
            sphereRenderer.material.color = new Color(sphereColor.r, sphereColor.g, sphereColor.b, currentAlpha);

            // --- 追加箇所：エフェクトの大きさに合わせて毎フレーム当たり判定を行う ---
            float currentRadius = currentScale / 2f; // Scaleは直径なので半分にして半径を求める
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, currentRadius);

            foreach (Collider hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Player") || hitCollider.transform.root.CompareTag("Player"))
                {
                    PlayerController hitPlayer = hitCollider.GetComponentInParent<PlayerController>();

                    // 「自分ではない」かつ「まだこの爆風に当たっていない」場合のみ処理
                    if (hitPlayer != null && hitPlayer.playerId != throwerId && !hitPlayers.Contains(hitPlayer))
                    {
                        hitPlayers.Add(hitPlayer); // 当たったリストに追加し、二重ヒットを防止

                        if (GameManager.instance != null)
                        {
                            GameManager.instance.AddScore(hitPlayer.playerId, bombScore);
                        }
                        hitPlayer.StartCoroutine(FreezePlayerRoutine(hitPlayer));
                    }
                }
            }

            yield return null;
        }

        Destroy(gameObject);
    }

    // BombItemControllerから移動させたフリーズ処理
    private IEnumerator FreezePlayerRoutine(PlayerController targetPlayer)
    {
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null) targetRb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(freezeDuration);

        if (targetPlayer != null) targetPlayer.enabled = true;
    }
}