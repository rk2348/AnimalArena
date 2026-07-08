using UnityEngine;
using System.Collections;

public class TransformItemController : MonoBehaviour
{
    [Header("Transformation Settings")]
    [Tooltip(" Prefab")]
    public GameObject transformPrefab;
    [Tooltip(" j")]
    public float transformDuration = 5.0f;
    [Tooltip(" SE")]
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
        if (collision.gameObject.CompareTag("Tree"))
        {
            // ???????????????????????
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

        if (collision.gameObject.CompareTag("Player") || collision.transform.root.CompareTag("Player"))
        {
            // PlayerController             
            PlayerController hitPlayer = collision.gameObject.GetComponentInParent<PlayerController>();

            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                // SE                 
                if (hitSE != null)
                {
                    AudioSource.PlayClipAtPoint(hitSE, transform.position);
                }

                if (GameManager.instance != null)
                {
                    GameManager.instance.AddScore(hitPlayer.playerId, 10);
                }

                hitPlayer.StartCoroutine(TransformPlayerRoutine(hitPlayer));

                if (generator != null) generator.ReleaseObject(gameObject);
                else Destroy(gameObject);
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

        if (this.delta > this.delete || transform.position.y < -10f)
        {
            if (generator != null) generator.ReleaseObject(gameObject);
            else Destroy(gameObject);
        }
    }

    private IEnumerator TransformPlayerRoutine(PlayerController targetPlayer)
    {
        if (targetPlayer.transform.Find("TransformedDummy") != null) yield break;

        // 1. 操作を無効化し、物理を完全に固定する
        targetPlayer.enabled = false;
        Rigidbody targetRb = targetPlayer.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            targetRb.linearVelocity = Vector3.zero;
            targetRb.angularVelocity = Vector3.zero;
            // isKinematic = true で外力・衝突による移動をすべて無効化（位置を完全固定）
            targetRb.isKinematic = true;
        }

        // 走りアニメーションを停止する
        Animator targetAnim = targetPlayer.GetComponentInChildren<Animator>();
        if (targetAnim != null) targetAnim.SetBool("isRunning", false);

        // 2.  iRenderer         
        Renderer[] originalRenderers = targetPlayer.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in originalRenderers)
        {
            r.enabled = false;
        }

        // 3.  Prefab         
        GameObject dummyObj = null;
        if (transformPrefab != null)
        {
            dummyObj = Instantiate(transformPrefab, targetPlayer.transform.position, targetPlayer.transform.rotation);
            dummyObj.name = "TransformedDummy";
            dummyObj.transform.SetParent(targetPlayer.transform);
        }

        // 4.          
        yield return new WaitForSeconds(transformDuration);

        // 5.          
        if (dummyObj != null) Destroy(dummyObj);
        foreach (Renderer r in originalRenderers)
        {
            if (r != null) r.enabled = true;
        }

        // 物理を元に戻す（残った速度が乗らないよう再度ゼロにしてから解除）
        if (targetRb != null)
        {
            targetRb.isKinematic = false;
            targetRb.linearVelocity = Vector3.zero;
            targetRb.angularVelocity = Vector3.zero;
        }

        if (targetPlayer != null) targetPlayer.enabled = true;
    }
}