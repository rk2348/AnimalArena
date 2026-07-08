using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Generator : MonoBehaviour
{
    // オブジェクトプール配列
    private ObjectPool<GameObject>[] pools;
    // どのオブジェクトがどのプールに属しているかを管理する辞書
    private Dictionary<GameObject, ObjectPool<GameObject>> poolDictionary = new Dictionary<GameObject, ObjectPool<GameObject>>();

    public GameObject[] obj;

    // スポーン位置の定義
    private Vector3[] targetPositions = new Vector3[]
    {
        new Vector3(4f, 1f, -2f),
        new Vector3(4f, 1f, -4f),
        new Vector3(4f, 1f, -6f),
        new Vector3(4f, 1f, 2f),
        new Vector3(4f, 1f, 4f),
        new Vector3(4f, 1f, 6f),
        new Vector3(-4f, 1f, -2f),
        new Vector3(-4f, 1f, -4f),
        new Vector3(-4f, 1f, -6f),
        new Vector3(-4f, 1f, 2f),
        new Vector3(-4f, 1f, 4f),
        new Vector3(-4f, 1f, 6f)
    };

    void Start()
    {
        // 登録されたobjの数だけプールを作成
        pools = new ObjectPool<GameObject>[obj.Length];
        for (int i = 0; i < obj.Length; i++)
        {
            int index = i; // クロージャ用にローカル変数にコピー
            pools[i] = new ObjectPool<GameObject>(
                () => CreatePooledItem(index), // オブジェクト生成時の処理
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                true,
                12,
                24
            );
        }

        // 初期配置
        foreach (Vector3 pos in targetPositions)
        {
            GetObject(pos);
        }
    }

    GameObject CreatePooledItem(int index)
    {
        GameObject item = Instantiate(obj[index]);

        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null) controller.generator = this;

        BombItemController bombController = item.GetComponent<BombItemController>();
        if (bombController != null) bombController.generator = this;

        TransformItemController transformController = item.GetComponent<TransformItemController>();
        if (transformController != null) transformController.generator = this;

        // ▼ 追加：卵のgeneratorをセット
        EggItemController eggController = item.GetComponent<EggItemController>();
        if (eggController != null) eggController.generator = this;

        return item;
    }

    void OnTakeFromPool(GameObject obj)
    {
        obj.SetActive(true);
    }

    void OnReturnedToPool(GameObject obj)
    {
        obj.SetActive(false);
    }

    void OnDestroyPoolObject(GameObject obj)
    {
        if (poolDictionary.ContainsKey(obj))
        {
            poolDictionary.Remove(obj);
        }
        Destroy(obj);
    }

    public GameObject GetObject(Vector3 spawnPosition)
    {
        int randomPoolIndex = Random.Range(0, pools.Length);
        ObjectPool<GameObject> selectedPool = pools[randomPoolIndex];

        GameObject item = selectedPool.Get();
        item.transform.position = spawnPosition;

        if (!poolDictionary.ContainsKey(item))
        {
            poolDictionary.Add(item, selectedPool);
        }

        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null) controller.initialPosition = spawnPosition;

        BombItemController bombController = item.GetComponent<BombItemController>();
        if (bombController != null) bombController.initialPosition = spawnPosition;

        TransformItemController transformController = item.GetComponent<TransformItemController>();
        if (transformController != null) transformController.initialPosition = spawnPosition;

        // 卵の初期位置をセット
        EggItemController eggController = item.GetComponent<EggItemController>();
        if (eggController != null) eggController.initialPosition = spawnPosition;

        return item;
    }

    public void ReleaseObject(GameObject obj)
    {
        Vector3 respawnPosition = obj.transform.position;

        ItemController controller = obj.GetComponent<ItemController>();
        if (controller != null) respawnPosition = controller.initialPosition;

        BombItemController bombController = obj.GetComponent<BombItemController>();
        if (bombController != null) respawnPosition = bombController.initialPosition;

        TransformItemController transformController = obj.GetComponent<TransformItemController>();
        if (transformController != null) respawnPosition = transformController.initialPosition;

        // 卵の初期位置を取得
        EggItemController eggController = obj.GetComponent<EggItemController>();
        if (eggController != null) respawnPosition = eggController.initialPosition;

        if (poolDictionary.TryGetValue(obj, out ObjectPool<GameObject> correctPool))
        {
            correctPool.Release(obj);
        }

        // 取得した正しい初期位置に新しいアイテムを再出現させる
        GetObject(respawnPosition);
    }
}