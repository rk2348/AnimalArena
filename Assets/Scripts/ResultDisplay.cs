using UnityEngine;
using UnityEngine.UI;

public class ResultDisplay : MonoBehaviour
{
    [Header("UI設定")]
    [Tooltip("Player1勝利時に表示する画像")]
    public GameObject p1WinImage;

    [Tooltip("Player2勝利時に表示する画像")]
    public GameObject p2WinImage;

    [Tooltip("引き分け時に表示する画像")]
    public GameObject drawImage;

    [Header("3D Model Settings")]
    [Tooltip("キャラクターのプレハブ配列 (CharSelectControllerと同じ順序で設定)")]
    public GameObject[] characterPrefabs;

    [Tooltip("勝者モデルを表示する位置 (Transform)")]
    public Transform winnerModelPosition;

    [Tooltip("再生するアニメーションのトリガー名")]
    public string winAnimTriggerName = "Win"; // アニメーターのトリガー名に合わせて変更してください

    void Start()
    {
        // 結果に応じた画像の表示
        ShowResultImage();

        // 勝者モデルの生成とアニメーション再生
        SpawnWinnerModel();
    }

    // 勝敗に応じて対応する画像だけを表示するメソッド
    void ShowResultImage()
    {
        // まず全部非表示にする
        if (p1WinImage != null) p1WinImage.SetActive(false);
        if (p2WinImage != null) p2WinImage.SetActive(false);
        if (drawImage != null) drawImage.SetActive(false);

        // 勝者IDに応じた画像を表示する
        int winnerID = GameManager.winnerID;

        if (winnerID == 1)
        {
            if (p1WinImage != null) p1WinImage.SetActive(true);
        }
        else if (winnerID == 2)
        {
            if (p2WinImage != null) p2WinImage.SetActive(true);
        }
        else
        {
            // 1でも2でもない場合は引き分けとして扱う
            if (drawImage != null) drawImage.SetActive(true);
        }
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
            // Y軸に180度回転を加える
            Quaternion spawnRotation = winnerModelPosition.rotation * Quaternion.Euler(0, 180f, 0);
            GameObject winnerModel = Instantiate(characterPrefabs[prefabIndex], winnerModelPosition.position, spawnRotation);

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