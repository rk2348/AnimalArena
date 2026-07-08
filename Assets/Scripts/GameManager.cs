using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("スコア設定")]
    public int p1Score = 0;
    public int p2Score = 0;

    [Header("UI設定")]
    public Text p1ScoreText; // Player1 Text     
    public Text p2ScoreText; // Player2 Text     

    [Header("SE設定")] // 追加
    [Tooltip("得点が増えたときに鳴らすSE")]
    public AudioClip scoreUpSE;
    private AudioSource audioSource;

    public static string winnerText = "";
    // 勝者のID (0: 引き分け, 1:1P, 2:2P)     
    public static int winnerID = 0;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        // 追加: AudioSourceコンポーネントを取得、なければ追加する
        audioSource = gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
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

        // 追加: スコアが増加したときにSEを再生する
        if (scoreUpSE != null && audioSource != null)
        {
            audioSource.PlayOneShot(scoreUpSE);
        }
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
            winnerID = 1; // 1P         
        }
        else if (p2Score > p1Score)
        {
            winnerText = "2P Win!";
            winnerID = 2; // 2P         
        }
        else
        {
            winnerText = "Draw";
            winnerID = 0; // 引き分け         
        }
        SceneManager.LoadScene("Results");
    }
}