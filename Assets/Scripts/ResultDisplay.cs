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

    [Tooltip("敗者モデルを表示する位置 (Transform)")]
    public Transform loserModelPosition;

    [Tooltip("勝者が再生するアニメーションのトリガー名")]
    public string winAnimTriggerName = "Win"; // アニメーターのトリガー名に合わせて変更してください

    [Tooltip("敗者が再生するアニメーションのトリガー名")]
    public string loseAnimTriggerName = "Lose"; // アニメーターのトリガー名に合わせて変更してください

    void Start()
    {
        // 結果に応じた画像の表示
        ShowResultImage();

        // 勝者・敗者モデルの生成とアニメーション再生
        SpawnResultModels();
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

    // 勝者と敗者のモデルを両方生成するメソッド
    void SpawnResultModels()
    {
        // プレハブ配列が未設定の場合は処理を抜ける
        if (characterPrefabs == null || characterPrefabs.Length == 0)
            return;

        int winnerID = GameManager.winnerID;

        if (winnerID == 1)
        {
            // Player1が勝者、Player2が敗者
            SpawnModel(CharacterSettings.P1SelectedID, winnerModelPosition, winAnimTriggerName);
            SpawnModel(CharacterSettings.P2SelectedID, loserModelPosition, loseAnimTriggerName);
        }
        else if (winnerID == 2)
        {
            // Player2が勝者、Player1が敗者
            SpawnModel(CharacterSettings.P2SelectedID, winnerModelPosition, winAnimTriggerName);
            SpawnModel(CharacterSettings.P1SelectedID, loserModelPosition, loseAnimTriggerName);
        }
        // 引き分けの場合はモデルを生成しない
        // (引き分けでも両者を表示したい場合はここに処理を追加してください)
    }

    // 指定したキャラクターを指定位置に生成し、指定アニメーションを再生する共通メソッド
    void SpawnModel(int prefabIndex, Transform spawnPosition, string animTriggerName)
    {
        // インデックスや表示位置が不正な場合は処理を抜ける
        if (prefabIndex < 0 || prefabIndex >= characterPrefabs.Length || spawnPosition == null)
            return;

        // Y軸に180度回転を加える
        Quaternion spawnRotation = spawnPosition.rotation * Quaternion.Euler(0, 180f, 0);
        GameObject model = Instantiate(characterPrefabs[prefabIndex], spawnPosition.position, spawnRotation);

        // 操作や物理演算が暴発しないように無効化する
        PlayerController pc = model.GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        Rigidbody rb = model.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        // アニメーションを再生する
        Animator anim = model.GetComponentInChildren<Animator>();
        if (anim != null)
        {
            anim.SetTrigger(animTriggerName);
        }
    }
}