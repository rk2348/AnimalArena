using UnityEngine;
using System.Collections;

public class DelayedActivate : MonoBehaviour
{
    [Header("設定")]
    [Tooltip("アクティブにするオブジェクト（複数指定可）")]
    public GameObject[] targetObjects;

    [Tooltip("アクティブにするまでの待機時間（秒）")]
    public float delayTime = 3f;

    void Start()
    {
        StartCoroutine(ActivateAfterDelay());
    }

    IEnumerator ActivateAfterDelay()
    {
        // 指定した秒数待機
        yield return new WaitForSeconds(delayTime);

        // 対象のオブジェクトをすべてアクティブにする
        foreach (GameObject obj in targetObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }
    }
}