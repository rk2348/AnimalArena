using UnityEngine;

public class ItemController : MonoBehaviour
{
    [Header("Item Settings")]
    [Tooltip(" Prefab")]
    public GameObject hitPrefab;
    [Tooltip(" Prefab Material")]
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
        if (col != null)
        {
            col.enabled = true;
        }
        isThrown = false;
        throwerId = 0;
        delta = 0f;
        // Rigidbody         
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
        Debug.Log($" : {collision.gameObject.name} / Tag: {collision.gameObject.tag}");

        // ---  TreeTag  ---         
        if (collision.gameObject.CompareTag("Tree"))
        {
            // 上面に当たったかどうかの判定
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

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponent<PlayerController>();
            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                //  Prefab Material                 
                if (hitPrefab != null)
                {
                    //  x, z -0.99                     
                    Vector3 spawnPos = new Vector3(collision.contacts[0].point.x, -0.99f, collision.contacts[0].point.z);
                    // X                     
                    GameObject effect = Instantiate(hitPrefab, spawnPos, Quaternion.Euler(270f, 0f, 0f));
                    // Renderer Material                     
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