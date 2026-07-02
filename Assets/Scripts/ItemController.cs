using UnityEngine;

public class ItemController : MonoBehaviour
{
    [HideInInspector] public bool isThrown = false;
    [HideInInspector] public int throwerId = 0;
    [HideInInspector] public Vector3 initialPosition; // �ǉ�: �{���̔z�u�ꏊ���L������ϐ�

    public Generator generator;
    float delete = 15.0f;
    float delta = 0;

    Rigidbody rb; // �ǉ�: �����������Z�b�g�p

    void Awake()
    {
        // �ŏ���Rigidbody���擾���Ă���
        rb = GetComponent<Rigidbody>();
    }

    // �I�u�W�F�N�g���A�N�e�B�u�ɂȂ�i�v�[��������o�����j���тɌĂ΂��
    void OnEnable()
    {
        // �e���Ԃ�������
        isThrown = false;
        throwerId = 0;
        delta = 0f;

        // �g���񂳂ꂽ�ۂɁA�O�̈ړ����x���]�̗͂��[���Ƀ��Z�b�g����
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isThrown) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerController hitPlayer = collision.gameObject.GetComponent<PlayerController>();

            // �������{�l�ȊO�ɓ��������ꍇ
            if (hitPlayer != null && hitPlayer.playerId != throwerId)
            {
                if (GameManager.instance != null)
                {
                    // �_�������Z
                    GameManager.instance.AddScore(hitPlayer.playerId, 10);
                }

                // ���������ʕ�����ʂ�������đ����Ɍ��̈ʒu�֍Ĕz�u����
                generator.ReleaseObject(gameObject);
            }
        }
        else if (collision.gameObject.CompareTag("Untagged") || collision.gameObject.CompareTag("Ground"))
        {
            // �n�ʂ�ǂɓ���������A�����̃A�C�e���ɖ߂�
            isThrown = false;
        }
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.delete)
        {
            // 15�b�o�߂�����v�[���ɕԂ��A���̈ʒu�ɍĔz�u����
            generator.ReleaseObject(gameObject);
        }

        if (transform.position.y < -10f)
        {
            generator.ReleaseObject(gameObject);
        }
    }
}