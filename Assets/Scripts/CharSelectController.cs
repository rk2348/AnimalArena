using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class CharSelectController : MonoBehaviour
{
    [Header("UI Settings")]
    [Tooltip("キャラクターの数")]
    public int characterCount = 4;

    [Tooltip("Player1 (RectTransform)")]
    public RectTransform p1Cursor;

    [Tooltip("Player2 (RectTransform)")]
    public RectTransform p2Cursor;

    [Tooltip("各キャラクターのX座標")]
    public float[] xPositions = new float[] { -600f, -200f, 200f, 600f };

    [Header("3D Model Settings")]
    [Tooltip("キャラクターのPrefab配列（PlayerSpawnerと同じものをセット）")]
    public GameObject[] characterPrefabs;

    [Tooltip("Player1のモデルを表示する位置（Transform）")]
    public Transform p1ModelPosition;
    [Tooltip("Player2のモデルを表示する位置（Transform）")]
    public Transform p2ModelPosition;

    [Tooltip("選択中の回転速度")]
    public float rotationSpeed = 150f;
    [Tooltip("決定時に再生するアニメーションのTrigger名")]
    public string poseTriggerName = "Selected";

    [Tooltip("セレクト画面用のアニメーターコントローラー（ここでアタッチします）")]
    public RuntimeAnimatorController selectAnimatorController;

    [Header("Scene Transition")]
    [Tooltip("遷移先のシーン名")]
    public string nextSceneName = "GameScene";

    // ▼ 追加：両者決定時に表示する画像と待機時間
    [Tooltip("2人とも決定したときに表示する画像（ImageコンポーネントのついたUIオブジェクト）")]
    public GameObject readyImage;

    [Tooltip("画像表示からシーン遷移までの時間（秒）")]
    public float transitionDelay = 5f;

    // 現在選択しているインデックス
    private int p1Index = 0;
    private int p2Index = 1;

    // 準備完了フラグ
    private bool p1Ready = false;
    private bool p2Ready = false;

    // カーソルのImageコンポーネント
    private Image p1Image;
    private Image p2Image;

    // 生成されたモデルの参照
    private GameObject p1CurrentModel;
    private GameObject p2CurrentModel;

    void Start()
    {
        if (p1Cursor != null) p1Image = p1Cursor.GetComponent<Image>();
        if (p2Cursor != null) p2Image = p2Cursor.GetComponent<Image>();

        characterCount = xPositions.Length;

        UpdateCursorPosition(p1Cursor, p1Index, 400f);
        UpdateCursorPosition(p2Cursor, p2Index, 200f);

        // ▼ 追加：開始時は画像を非表示にしておく
        if (readyImage != null) readyImage.SetActive(false);

        // 初期モデルの生成
        SpawnModel(1, p1Index);
        SpawnModel(2, p2Index);
    }

    void Update()
    {
        // 選択中キャラクターの回転処理
        RotateModel(p1CurrentModel, p1Ready);
        RotateModel(p2CurrentModel, p2Ready);

        // Player1
        if (!p1Ready)
        {
            if (Input.GetKeyDown(KeyCode.D)) ChangeCharacter(1, 1);
            if (Input.GetKeyDown(KeyCode.A)) ChangeCharacter(1, -1);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                p1Ready = true;
                if (p1Image != null) p1Image.color = Color.red;

                if (p1CurrentModel != null)
                {
                    p1CurrentModel.transform.rotation = Quaternion.Euler(0, 180f, 0);
                }

                PlayPose(p1CurrentModel);
                CheckBothReady();
            }
        }

        // Player2
        if (!p2Ready)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow)) ChangeCharacter(2, 1);
            if (Input.GetKeyDown(KeyCode.LeftArrow)) ChangeCharacter(2, -1);

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                p2Ready = true;
                if (p2Image != null) p2Image.color = Color.red;

                if (p2CurrentModel != null)
                {
                    p2CurrentModel.transform.rotation = Quaternion.Euler(0, 180f, 0);
                }

                PlayPose(p2CurrentModel);
                CheckBothReady();
            }
        }

        if (!p1Ready) UpdateCursorPosition(p1Cursor, p1Index, 400f);
        if (!p2Ready) UpdateCursorPosition(p2Cursor, p2Index, 200f);
    }

    // キャラクターの変更とモデルの再生成を行うメソッド
    void ChangeCharacter(int playerId, int direction)
    {
        if (playerId == 1)
        {
            MoveCursor(ref p1Index, direction);
            SpawnModel(1, p1Index);
        }
        else
        {
            MoveCursor(ref p2Index, direction);
            SpawnModel(2, p2Index);
        }
    }

    void MoveCursor(ref int index, int direction)
    {
        index += direction;
        if (index < 0) index = characterCount - 1;
        else if (index >= characterCount) index = 0;
    }

    // Prefabを指定位置に生成するメソッド
    void SpawnModel(int playerId, int index)
    {
        if (characterPrefabs == null || index >= characterPrefabs.Length) return;

        if (playerId == 1)
        {
            if (p1CurrentModel != null) Destroy(p1CurrentModel);

            if (p1ModelPosition != null)
            {
                p1CurrentModel = Instantiate(characterPrefabs[index], p1ModelPosition.position, p1ModelPosition.rotation);
                SetupSpawnedModel(p1CurrentModel);
            }
        }
        else if (playerId == 2)
        {
            if (p2CurrentModel != null) Destroy(p2CurrentModel);

            if (p2ModelPosition != null)
            {
                p2CurrentModel = Instantiate(characterPrefabs[index], p2ModelPosition.position, p2ModelPosition.rotation);
                SetupSpawnedModel(p2CurrentModel);
            }
        }
    }

    // 生成したモデルのY軸180度回転、アニメーションのアタッチ、不要コンポーネントの無効化を行うメソッド
    void SetupSpawnedModel(GameObject model)
    {
        model.transform.rotation = Quaternion.Euler(0, 180f, 0);

        Animator anim = model.GetComponentInChildren<Animator>();
        if (anim == null)
        {
            anim = model.AddComponent<Animator>();
        }

        if (selectAnimatorController != null)
        {
            anim.runtimeAnimatorController = selectAnimatorController;
        }

        PlayerController pc = model.GetComponent<PlayerController>();
        if (pc != null) pc.enabled = false;

        Rigidbody rb = model.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
    }

    void UpdateCursorPosition(RectTransform cursor, int index, float yOffset)
    {
        if (cursor != null && index >= 0 && index < xPositions.Length)
        {
            cursor.anchoredPosition = new Vector2(xPositions[index], yOffset);
        }
    }

    void RotateModel(GameObject model, bool isReady)
    {
        if (!isReady && model != null)
        {
            model.transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
    }

    void PlayPose(GameObject model)
    {
        if (model != null)
        {
            Animator anim = model.GetComponentInChildren<Animator>();
            if (anim != null)
            {
                anim.SetTrigger(poseTriggerName);
            }
        }
    }

    void CheckBothReady()
    {
        if (p1Ready && p2Ready)
        {
            StartCoroutine(LoadGameSceneCoroutine());
        }
    }

    IEnumerator LoadGameSceneCoroutine()
    {
        // ▼ 変更：画像を表示してから5秒待つ
        if (readyImage != null) readyImage.SetActive(true);

        yield return new WaitForSeconds(transitionDelay);

        CharacterSettings.P1SelectedID = p1Index;
        CharacterSettings.P2SelectedID = p2Index;

        SceneManager.LoadScene(nextSceneName);
    }
}