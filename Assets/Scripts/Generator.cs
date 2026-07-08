using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UIElements;

public class Generator : MonoBehaviour
{
    // プレハブの種類ごとのプールを管理する配列
    private ObjectPool<GameObject>[] pools;

    // 生成されたアイテムが「どのプール出身か」を記憶しておく辞書
    private Dictionary<GameObject, ObjectPool<GameObject>> poolDictionary = new Dictionary<GameObject, ObjectPool<GameObject>>();

    public GameObject[] obj;

    // 指定された12個の座標の配列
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
        // 登録されたプレハブ（obj）の数だけプールを作成する
        pools = new ObjectPool<GameObject>[obj.Length];

        for (int i = 0; i < obj.Length; i++)
        {
            int index = i; // クロージャ問題の対策
            pools[i] = new ObjectPool<GameObject>(
                () => CreatePooledItem(index), // どのプレハブを生成するか指定
                OnTakeFromPool,
                OnReturnedToPool,
                OnDestroyPoolObject,
                true,
                12,
                24
            );
        }

        // スタート時に、12箇所すべてに一斉にオブジェクトを配置する
        foreach (Vector3 pos in targetPositions)
        {
            GetObject(pos);
        }
    }

    GameObject CreatePooledItem(int index)
    {
        GameObject item = Instantiate(obj[index]);

        // 通常のアイテム用
        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null) controller.generator = this;

        // ボムアイテム用を追加
        BombItemController bombController = item.GetComponent<BombItemController>();
        if (bombController != null) bombController.generator = this;

        // 変身アイテム用を追加
        TransformItemController transformController = item.GetComponent<TransformItemController>();
        if (transformController != null) transformController.generator = this;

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
        // 辞書からも削除しておく
        if (poolDictionary.ContainsKey(obj))
        {
            poolDictionary.Remove(obj);
        }
        Destroy(obj);
    }

    // 引数で座標を受け取り、取り出したオブジェクトをその位置に配置する
    public GameObject GetObject(Vector3 spawnPosition)
    {
        // 毎回「どのプールから取り出すか」をランダムに決定する
        int randomPoolIndex = Random.Range(0, pools.Length);
        ObjectPool<GameObject> selectedPool = pools[randomPoolIndex];

        // 選ばれたプールからアイテムを取得
        GameObject item = selectedPool.Get();
        item.transform.position = spawnPosition;

        // 返却時に迷子にならないよう「このアイテムはどのプール出身か」を登録
        if (!poolDictionary.ContainsKey(item))
        {
            poolDictionary.Add(item, selectedPool);
        }

        ItemController controller = item.GetComponent<ItemController>();
        if (controller != null)
        {
            controller.initialPosition = spawnPosition;
        }

        return item;
    }

    public void ReleaseObject(GameObject obj)
    {
        ItemController controller = obj.GetComponent<ItemController>();
        Vector3 respawnPosition = controller != null ? controller.initialPosition : obj.transform.position;

        // プールを検索し、正しいプールに返却する
        if (poolDictionary.TryGetValue(obj, out ObjectPool<GameObject> correctPool))
        {
            correctPool.Release(obj);
        }

        // 記憶しておいた「本来の定位置」に、ランダムな新しいオブジェクトを配置する
        GetObject(respawnPosition);
    }
}