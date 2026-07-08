using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("スコア")]
    public int p1Score = 0;
    public int p2Score = 0;

    [Header("UI")]
    public Text p1ScoreText; // Player1 Text
    public Text p2ScoreText; // Player2 Text

    public static string winnerText = "";
    // 勝者のIDを保存する変数を追加 (0:引き分け, 1:1P, 2:2P)
    public static int winnerID = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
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
        UpdateScoreUI();
    }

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
            winnerText = "1P Win!";
            winnerID = 1; // 1Pの勝利を記録
        }
        else if (p2Score > p1Score)
        {
            winnerText = "2P Win!";
            winnerID = 2; // 2Pの勝利を記録
        }
        else
        {
            winnerText = "Draw";
            winnerID = 0; // 引き分けを記録
        }

        SceneManager.LoadScene("Results");
    }
}