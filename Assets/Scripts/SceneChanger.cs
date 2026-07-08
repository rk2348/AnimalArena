using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string sceneName; // インスペクターで遷移先のシーン名を指定
    [SerializeField] private float delayTime = 3f; // 待機時間(秒)

    private bool isChanging = false; // 二重実行防止フラグ

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isChanging)
        {
            isChanging = true;
            StartCoroutine(ChangeSceneAfterDelay());
        }
    }

    private IEnumerator ChangeSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayTime);
        SceneManager.LoadScene(sceneName);
    }
}