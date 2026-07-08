using UnityEngine;
using System.Collections;

public class EggItemController : MonoBehaviour
{
    [Header("Egg Settings")]
    [Tooltip("ヒットしたときのスコア")]
    public int eggScore = 20;

    [Tooltip("Playerに当たったときに表示するヒヨコPrefab")]
    public GameObject hiyokoPrefab;

    [Tooltip("ヒヨコが表示され続ける時間（秒）")]
    public float hiyokoDuration = 10.0f;

    [Tooltip("当たったプレイヤーをフリーズさせる時間（秒）0なら停止しない")]
    public float freezeDuration = 2.0f;

    [Tooltip("卵が割れたときのSE")]
    public AudioClip crackSE;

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
        // 木の上に乗ったときの処理（爆弾と同じ挙動）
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

        // 投げられていない卵は反応しない
        if (!isThrown) return;

        // Playerに当たった場合の処理
        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponentInParent<PlayerController>();

            // 投げた本人には当たらない
            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                Crack(hitPlayer);
            }
            return;
        }

        // 地面などに当たった場合はそのまま割れて消える（ヒヨコは出ない）
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Untagged"))
        {
            Crack(null);
        }
    }

    // 卵が割れる処理。hitPlayerがnullでなければヒヨコを出す
    void Crack(PlayerController hitPlayer)
    {
        // 見た目を消す
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer ren in renderers)
        {
            ren.enabled = false;
        }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        // SE再生（2Dサウンド）
        if (crackSE != null)
        {
            GameObject audioObj = new GameObject("EggCrackAudioTemp");
            AudioSource audioSource = audioObj.AddComponent<AudioSource>();
            audioSource.clip = crackSE;
            audioSource.spatialBlend = 0f;
            audioSource.volume = 1.0f;
            audioSource.Play();
            Destroy(audioObj, crackSE.length);
        }

        // Playerに当たった場合のみ、スコア加算・ヒヨコ表示・フリーズを行う
        if (hitPlayer != null)
        {
            // スコア加算
            if (GameManager.instance != null)
            {
                GameManager.instance.AddScore(hitPlayer.playerId, eggScore);
            }

            // ヒヨコPrefabを当たったプレイヤーの位置に生成
            if (hiyokoPrefab != null)
            {
                // プレイヤーの向きにX軸270度の回転を加える
                Quaternion hiyokoRotation = hitPlayer.transform.rotation * Quaternion.Euler(270f, 0f, 0f);

                GameObject hiyoko = Instantiate(
                    hiyokoPrefab,
                    hitPlayer.transform.position,
                    hiyokoRotation);

                // 一定時間後にヒヨコを削除
                Destroy(hiyoko, hiyokoDuration);
            }
            else
            {
                Debug.LogWarning("hiyokoPrefab が設定されていません。Inspectorを確認してください。");
            }

            // プレイヤーをフリーズさせる（freezeDurationが0より大きい場合のみ）
            if (freezeDuration > 0f)
            {
                hitPlayer.StartCoroutine(FreezePlayerRoutine(hitPlayer, freezeDuration));
            }
        }

        // プールに返却、なければ削除
        if (generator != null) generator.ReleaseObject(gameObject);
        else Destroy(gameObject);
    }

    // プレイヤーを一定時間フリーズさせる処理
    private IEnumerator FreezePlayerRoutine(PlayerController targetPlayer, float duration)
    {
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null) targetRb.linearVelocity = Vector3.zero;

        yield return new WaitForSeconds(duration);

        if (targetPlayer != null) targetPlayer.enabled = true;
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
}