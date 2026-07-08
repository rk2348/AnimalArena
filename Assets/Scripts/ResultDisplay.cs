using UnityEngine;
using UnityEngine.UI;

public class ResultDisplay : MonoBehaviour
{
    [Header("UI設定")]
    public Text resultText;

    [Header("3D Model Settings")]
    [Tooltip("キャラクターのプレハブ配列 (CharSelectControllerと同じ順序で設定)")]
    public GameObject[] characterPrefabs;

    [Tooltip("勝者モデルを表示する位置 (Transform)")]
    public Transform winnerModelPosition;

    [Tooltip("再生するアニメーションのトリガー名")]
    public string winAnimTriggerName = "Win"; // アニメーターのトリガー名に合わせて変更してください

    void Start()
    {
        // テキストの表示
        if (resultText != null)
        {
            resultText.text = GameManager.winnerText;
        }

        // 勝者モデルの生成とアニメーション再生
        SpawnWinnerModel();
    }

    void SpawnWinnerModel()
    {
        // プレハブ配列や表示位置が未設定の場合は処理を抜ける
        if (characterPrefabs == null || characterPrefabs.Length == 0 || winnerModelPosition == null)
            return;

        int winnerID = GameManager.winnerID;
        int prefabIndex = -1;

        // 勝者に応じて表示するキャラクターIDを決定する
        if (winnerID == 1)
        {
            prefabIndex = CharacterSettings.P1SelectedID;
        }
        else if (winnerID == 2)
        {
            prefabIndex = CharacterSettings.P2SelectedID;
        }

        // 引き分け以外の処理 (モデルを生成)
        if (prefabIndex >= 0 && prefabIndex < characterPrefabs.Length)
        {
            // --- 修正: Y軸に180度回転を加える ---
            Quaternion spawnRotation = winnerModelPosition.rotation * Quaternion.Euler(0, 180f, 0);
            GameObject winnerModel = Instantiate(characterPrefabs[prefabIndex], winnerModelPosition.position, spawnRotation);
            // ------------------------------------

            // 操作や物理演算が暴発しないように無効化する
            PlayerController pc = winnerModel.GetComponent<PlayerController>();
            if (pc != null) pc.enabled = false;

            Rigidbody rb = winnerModel.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            // アニメーションを再生する
            Animator anim = winnerModel.GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.SetTrigger(winAnimTriggerName);
            }
        }
    }
}