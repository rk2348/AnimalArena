using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("スコア")]
    public int p1Score = 0;
    public int p2Score = 0;

    [Header("UI設定")]
    public Text p1ScoreText; // Player1のスコア表示Text
    public Text p2ScoreText; // Player2のスコア表示Text

    public static string winnerText = "";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        // ゲーム開始時にスコア表示をリセット
        UpdateScoreUI();
    }

    public void AddScore(int hitPlayerId, int score)
    {
        if (hitPlayerId == 2)
        {
            p1Score += score;
        }
        else if (hitPlayerId == 1)
        {
            p2Score += score;
        }

        // スコアが変わったら画面の文字を更新
        UpdateScoreUI();
    }

    // 画面のテキストを書き換える処理
    void UpdateScoreUI()
    {
        if (p1ScoreText != null)
        {
            p1ScoreText.text = "1P : " + p1Score;
        }

        if (p2ScoreText != null)
        {
            p2ScoreText.text = "2P : " + p2Score;
        }
    }

    public void GameOver()
    {
        if (p1Score > p2Score)
        {
            winnerText = "1P の勝ち！";
        }
        else if (p2Score > p1Score)
        {
            winnerText = "2P の勝ち！";
        }
        else
        {
            winnerText = "引き分け！";
        }

        SceneManager.LoadScene("Results");
    }
}