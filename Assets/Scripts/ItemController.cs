using UnityEngine;
using UnityEngine.Pool;

public class ItemController : MonoBehaviour
{
    [HideInInspector] public bool isThrown = false;
    [HideInInspector] public int throwerId = 0;
    public Generator generator;
    float delete = 15.0f;
    float delta = 0;

    /*private void Start()
    {
        generator = GetComponent<Generator>();
    }*/

    void OnCollisionEnter(Collision collision)
    {
        if (!isThrown) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponent<PlayerController>();

            // 投げた本人以外に当たった場合
            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                if (GameManager.instance != null)
                {
                    // 点数を加算
                    GameManager.instance.AddScore(hitPlayer.playerId, 10);
                }

                //当たった果物を画面から消す
                isThrown = false;
                delta = 0f;
                generator.ReleaseObject(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Untagged") || collision.gameObject.CompareTag("Ground"))
        {
            // 地面や壁に当たったら、ただのアイテムに戻る
            isThrown = false;
        }
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.delete)
        {
            this.delta = 0;
            generator.ReleaseObject(gameObject);
        }
    }
}