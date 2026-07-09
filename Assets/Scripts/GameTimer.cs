using UnityEngine;
using TMPro;
using System.Collections;

public class GameTimer : MonoBehaviour
{
    [Header("UI設定")]
    [Tooltip("残り時間を表示するTextMeshProコンポーネント")]
    public TextMeshProUGUI timerText;

    [Header("ゲーム設定")]
    [Tooltip("ゲームの制限時間（秒）")]
    public float gameTime = 60f;

    [Tooltip("ゲーム開始前の待機時間（PlayerSpawnerのwaitTimeと合わせる）")]
    public float startDelay = 3f;

    void Start()
    {
        if (timerText == null)
        {
            Debug.LogError("GameTimerにTextMeshProが設定されていません！");
            return;
        }

        // スタートと同時にタイマーの処理（コルーチン）を開始
        StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
        yield return new WaitForSeconds(startDelay);

        float currentTime = gameTime;

        while (currentTime > 0)
        {
            currentTime -= Time.deltaTime;

            timerText.text = Mathf.CeilToInt(currentTime).ToString();

            yield return null;
        }

        timerText.text = "0";

        TimeUp();
    }

    void TimeUp()
    {
        Debug.Log("タイムアップ！");

        // 画面内に存在するすべての PlayerController を探し出す
        PlayerController[] players = FindObjectsOfType<PlayerController>();

        // 見つけたすべてのプレイヤーの操作をオフにする
        foreach (PlayerController p in players)
        {
            p.enabled = false;
        }

        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
    }
}