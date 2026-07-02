using UnityEngine;
using System.Collections;

public class PlayerSpawner : MonoBehaviour
{
    [Header("キャラクターのプレハブ一覧")]
    [Tooltip("選択画面と同じ順番でキャラクターのプレハブを登録してください")]
    public GameObject[] characterPrefabs;

    [Header("スポーン位置")]
    [Tooltip("Player1が出現する場所のTransform")]
    public Transform p1SpawnPoint;
    [Tooltip("Player2が出現する場所のTransform")]
    public Transform p2SpawnPoint;

    [Header("ゲーム開始設定")]
    [Tooltip("スポーンしてから動けるようになるまでの時間（秒）")]
    public float waitTime = 3f;

    void Start()
    {
        if (characterPrefabs == null || characterPrefabs.Length == 0)
        {
            Debug.LogError("PlayerSpawnerにキャラクターのプレハブが設定されていません！");
            return;
        }

        // --- Player 1 生成 ---
        // Player1は回転なし (Quaternion.identity)
        GameObject p1 = Instantiate(characterPrefabs[CharacterSettings.P1SelectedID], p1SpawnPoint.position, Quaternion.identity);
        PlayerController p1Controller = p1.GetComponent<PlayerController>();
        if (p1Controller != null)
        {
            p1Controller.playerId = 1;
            p1Controller.enabled = false; // 一旦スクリプトを停止して動けなくする
        }

        // --- Player 2 生成 ---
        // 【修正】Player2をY軸で180度回転させて生成 (Quaternion.Euler(0, 180f, 0))
        GameObject p2 = Instantiate(characterPrefabs[CharacterSettings.P2SelectedID], p2SpawnPoint.position, Quaternion.Euler(0, 180f, 0));
        PlayerController p2Controller = p2.GetComponent<PlayerController>();
        if (p2Controller != null)
        {
            p2Controller.playerId = 2;
            p2Controller.enabled = false; // 一旦スクリプトを停止して動けなくする
        }

        // 3秒後に動かせるようにするタイマー（コルーチン）を開始
        StartCoroutine(EnablePlayersRoutine(p1Controller, p2Controller));
    }

    // --- 待機してからスクリプトをオンにする処理 ---
    IEnumerator EnablePlayersRoutine(PlayerController p1, PlayerController p2)
    {
        // 指定した秒数（waitTime）だけ処理をここで一時停止する
        yield return new WaitForSeconds(waitTime);

        // 時間が経ったら両プレイヤーのスクリプトをオンにして操作可能にする
        if (p1 != null) p1.enabled = true;
        if (p2 != null) p2.enabled = true;
    }
}