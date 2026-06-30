using UnityEngine;
using UnityEngine.Pool;

public class Generator : MonoBehaviour
{
    ObjectPool<GameObject> pool;
    public GameObject[] obj;
    float span = 3.0f;
    float delta = 0;

    void Start()
    {
        // オブジェクトプールのインスタンスを生成
        pool = new ObjectPool<GameObject>(
            CreatePooledItem,       // オブジェクト生成の際の処理
            OnTakeFromPool,         // オブジェクトを取り出す際の処理
            OnReturnedToPool,       // オブジェクトを返却する際の処理
            OnDestroyPoolObject,    // プールが上限を超えた場合の処理
            true,                   // すでにプール内にいるオブジェクトを返却した際にエラー表示するか
            10,                      // 初期のプールの容量
            20);                    // プール内オブジェクトの上限数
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
        obj.transform.position = new Vector3(Random.Range(-5f, 5f), 0f, Random.Range(-12f, 12f));  // オブジェクトの座標を指定する処理
    }

    // オブジェクトを返却する際の処理
    void OnReturnedToPool(GameObject obj)
    {
        obj.SetActive(false);   // オブジェクトを非アクティブにする処理
    }

    // プールが上限を超えた場合の処理
    void OnDestroyPoolObject(GameObject obj)
    {
        Destroy(obj);    // オブジェクトを破壊する処理
    }

    public GameObject GetObject()
    {
        return pool.Get();
    }

    public void ReleaseObject(GameObject obj)
    {
        pool.Release(obj);  // プールにオブジェクトを返却する処理
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0;
            GetObject();
        }
    }
}