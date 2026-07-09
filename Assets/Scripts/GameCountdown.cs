using UnityEngine;
using TMPro; // TextMeshProを使うために必須
using System.Collections;

public class GameCountdown : MonoBehaviour
{
    [Header("UI設定")]
    [Tooltip("カウントダウンを表示するTextMeshProコンポーネント")]
    public TextMeshProUGUI countdownText;

    [Header("カウントダウン設定")]
    [Tooltip("何秒からカウントダウンを開始するか")]
    public int countdownTime = 3;

    void Start()
    {
        if (countdownText == null)
        {
            Debug.LogError("GameCountdownにTextMeshProが設定されていません！");
            return;
        }

        // ゲーム開始と同時にカウントダウンを開始
        StartCoroutine(CountdownRoutine());
    }

    IEnumerator CountdownRoutine()
    {
        int currentTime = countdownTime;

        // currentTimeが0より大きい間、1秒ごとにループ処理を実行
        while (currentTime > 0)
        {
            countdownText.text = currentTime.ToString();

            // 1秒待機
            yield return new WaitForSeconds(1f);
            currentTime--;
        }

        // カウントが0になったら「GO!」を表示
        countdownText.text = "GO!";

        // 「GO!」を1秒間表示したあと、テキストそのものを非表示にする
        yield return new WaitForSeconds(1f);
        countdownText.gameObject.SetActive(false);
    }
}