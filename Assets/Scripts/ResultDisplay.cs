using UnityEngine;
using UnityEngine.UI;

public class ResultDisplay : MonoBehaviour
{
    [Header("結果を表示するUIテキスト")]
    public Text resultText;

    void Start()
    {
        // シーンが始まった瞬間に、GameManagerに保存されている勝者の文字を表示する
        if (resultText != null)
        {
            resultText.text = GameManager.winnerText;
        }
    }
}
