using UnityEngine;
using UnityEngine.Pool;

public class Generator : MonoBehaviour
{
    ObjectPool<GameObject> pool;
    public GameObject[] obj;

    // ※Updateでの定期生成は行わないため、spanとdeltaは削除しました

    // 指定された12個の座標の配列
    private Vector3[] targetPositions = new Vector3[]
    {
        new Vector3(5.3f, 0.6f, -9f),
        new Vector3(5.3f, 0.6f, -6f),
        new Vector3(5.3f, 0.6f, -3f),
        new Vector3(5.3f, 0.6f, 3f),
        new Vector3(5.3f, 0.6f, 6f),
        new Vector3(5.3f, 0.6f, 9f),
        new Vector3(-5.3f, 0.6f, -9f),
        new Vector3(-5.3f, 0.6f, -6f),
        new Vector3(-5.3f, 0.6f, -3f),
        new Vector3(-5.3f, 0.6f, 3f),
        new Vector3(-5.3f, 0.6f, 6f),
        new Vector3(-5.3f, 0.6f, 9f)
    };

    void Start()
    {
        // オブジェクトプールのインスタンスを生成
        pool = new ObjectPool<GameObject>(
            CreatePooledItem,       // オブジェクト生成の際の処理
            OnTakeFromPool,         // オブジェクトを取り出す際の処理
            OnReturnedToPool,       // オブジェクトを返却する際の処理
            OnDestroyPoolObject,    // プールが上限を超えた場合の処理
            true,                   // すでにプール内にいるオブジェクトを返却した際にエラー表示するか
            12,                     // 初期のプールの容量（★12箇所同時に出すので12に変更）
            24);                    // プール内オブジェクトの上限数

        // スタート時に、12箇所すべてに一斉にオブジェクトを配置する
        foreach (Vector3 pos in targetPositions)
        {
            GetObject(pos);
        }
    }

    // オブジェクト生成の際の処理
    GameObject CreatePooledItem()
    {
        GameObject item = Instantiate(obj[Random.Range(0, obj.Length)]);

        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null)
        {
            controller.generator = this;
        }

        return item;
    }

    // オブジェクトを取り出す際の処理
    void OnTakeFromPool(GameObject obj)
    {
        obj.SetActive(true);    // オブジェクトをアクティブにする処理
    }

    // オブジェクトを返却する際の処理
    void OnReturnedToPool(GameObject obj)
    {
        obj.SetActive(false);
    }

    // プールが上限を超えた場合の処理
    void OnDestroyPoolObject(GameObject obj)
    {
        Destroy(obj);
    }

    // 引数で座標を受け取り、取り出したオブジェクトをその位置に配置する
    public GameObject GetObject(Vector3 spawnPosition)
    {
        GameObject item = pool.Get();
        item.transform.position = spawnPosition; // オブジェクトの座標を指定する処理
        return item;
    }

    public void ReleaseObject(GameObject obj)
    {
        Vector3 lastPosition = obj.transform.position;

        pool.Release(obj);  // プールにオブジェクトを返却する処理

        // 記憶しておいた元の位置に、即座に新しいオブジェクトを配置する
        GetObject(lastPosition);
    }
}