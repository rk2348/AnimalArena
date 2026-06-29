using UnityEngine;

public class ItemController : MonoBehaviour
{
    [HideInInspector] public bool isThrown = false;
    [HideInInspector] public int throwerId = 0;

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

                // 【追加】当たった果物を画面から消す
                Destroy(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Untagged") || collision.gameObject.CompareTag("Ground"))
        {
            // 地面や壁に当たったら、ただの落ちているアイテムに戻る
            isThrown = false;
        }
    }
}