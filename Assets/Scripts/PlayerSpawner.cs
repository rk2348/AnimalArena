// PlayerSpawner.cs
using UnityEngine;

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

    void Start()
    {
        // プレハブが設定されていない場合はエラーを防ぐ
        if (characterPrefabs == null || characterPrefabs.Length == 0)
        {
            Debug.LogError("PlayerSpawnerにキャラクターのプレハブが設定されていません！");
            return;
        }

        // --- Player 1 生成 ---
        // 選択されたIDのプレハブを取り出し、P1の位置に生成
        GameObject p1 = Instantiate(characterPrefabs[CharacterSettings.P1SelectedID], p1SpawnPoint.position, Quaternion.identity);

        // 生成したキャラのPlayerControllerを取得し、操作IDを「1(WASD)」に設定
        PlayerController p1Controller = p1.GetComponent<PlayerController>();
        if (p1Controller != null) p1Controller.playerId = 1;


        // --- Player 2 生成 ---
        // 選択されたIDのプレハブを取り出し、P2の位置に生成
        GameObject p2 = Instantiate(characterPrefabs[CharacterSettings.P2SelectedID], p2SpawnPoint.position, p2SpawnPoint.rotation);

        // 生成したキャラのPlayerControllerを取得し、操作IDを「2(矢印キー)」に設定
        PlayerController p2Controller = p2.GetComponent<PlayerController>();
        if (p2Controller != null) p2Controller.playerId = 2;
    }
}