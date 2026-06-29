using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // 画像の色を変えるために必要
using System.Collections; // コルーチン(待機処理)に必要

public class CharSelectController : MonoBehaviour
{
    [Header("キャラクター設定")]
    [Tooltip("選択できるキャラクターの総数")]
    public int characterCount = 2;

    [Header("UIカーソルの設定")]
    [Tooltip("Player1用のカーソル画像(RectTransform)")]
    public RectTransform p1Cursor;
    [Tooltip("Player2用のカーソル画像(RectTransform)")]
    public RectTransform p2Cursor;

    [Tooltip("キャラクターアイコン同士の間隔(X軸)")]
    public float xOffset = 150f;
    [Tooltip("最初のキャラクターアイコンの基準位置")]
    public Vector2 startPos = new Vector2(-75f, 0);

    [Header("シーン遷移")]
    [Tooltip("次に読み込むゲーム本編のシーン名")]
    public string nextSceneName = "GameScene";

    // 現在選択しているID
    private int p1Index = 0;
    private int p2Index = 1;

    // それぞれが決定したかどうかのフラグ
    private bool p1Ready = false;
    private bool p2Ready = false;

    // 画像の色を変えるためのImageコンポーネント
    private Image p1Image;
    private Image p2Image;

    void Start()
    {
        // インスペクターで設定したカーソルからImageコンポーネントを取得
        if (p1Cursor != null) p1Image = p1Cursor.GetComponent<Image>();
        if (p2Cursor != null) p2Image = p2Cursor.GetComponent<Image>();

        // 初期位置の更新
        UpdateCursorPosition(p1Cursor, p1Index, 50f);
        UpdateCursorPosition(p2Cursor, p2Index, -50f);
    }

    void Update()
    {
        // --- Player 1 の操作 (まだ決定していない場合のみ) ---
        if (!p1Ready)
        {
            // A/Dキーで移動
            if (Input.GetKeyDown(KeyCode.D)) MoveCursor(ref p1Index, 1);
            if (Input.GetKeyDown(KeyCode.A)) MoveCursor(ref p1Index, -1);

            // スペースキーで決定
            if (Input.GetKeyDown(KeyCode.Space))
            {
                p1Ready = true;
                if (p1Image != null) p1Image.color = Color.red; // カーソルを赤色にする
                CheckBothReady(); // 2人とも準備完了かチェック
            }
        }

        // --- Player 2 の操作 (まだ決定していない場合のみ) ---
        if (!p2Ready)
        {
            // 左右矢印キーで移動
            if (Input.GetKeyDown(KeyCode.RightArrow)) MoveCursor(ref p2Index, 1);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) MoveCursor(ref p2Index, -1);

            // エンターキーで決定
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                p2Ready = true;
                if (p2Image != null) p2Image.color = Color.red; // カーソルを赤色にする
                CheckBothReady(); // 2人とも準備完了かチェック
            }
        }

        // カーソル位置の更新 (決定後は動かさない)
        if (!p1Ready) UpdateCursorPosition(p1Cursor, p1Index, 50f);
        if (!p2Ready) UpdateCursorPosition(p2Cursor, p2Index, -50f);
    }

    // カーソルを移動させる処理
    void MoveCursor(ref int index, int direction)
    {
        index += direction;
        if (index < 0) index = characterCount - 1;
        else if (index >= characterCount) index = 0;
    }

    // カーソルのUI座標を更新する処理
    void UpdateCursorPosition(RectTransform cursor, int index, float yOffset)
    {
        if (cursor != null)
        {
            cursor.anchoredPosition = new Vector2(startPos.x + (index * xOffset), startPos.y + yOffset);
        }
    }

    // 両方のプレイヤーが決定したか確認する処理
    void CheckBothReady()
    {
        if (p1Ready && p2Ready)
        {
            // 2人とも決定したら、少し待ってからシーンを読み込む
            StartCoroutine(LoadGameSceneCoroutine());
        }
    }

    // シーン遷移のコルーチン（待機処理）
    IEnumerator LoadGameSceneCoroutine()
    {
        // 色が変わったのを確認できるように 0.5秒待つ
        yield return new WaitForSeconds(0.5f);

        // 選んだIDを静的クラスに保存
        CharacterSettings.P1SelectedID = p1Index;
        CharacterSettings.P2SelectedID = p2Index;

        // ゲームシーンをロード
        SceneManager.LoadScene(nextSceneName);
    }
}