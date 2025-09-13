using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKManager : MonoBehaviour
{
    public InverseKinematics m_root;   // Vai của cánh tay này
    public InverseKinematics m_role;   // Khuỷu tay
    public GameObject m_target;        // Bàn tay (target)

    [Header("Config")]
    public bool isLeftArm = true;      // Đánh dấu đây là tay trái hay tay phải
    public Transform characterRoot;    // Transform gốc của nhân vật (để biết hướng nhìn)

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer m_upperArmSprite;
    [SerializeField] private SpriteRenderer m_forearmSprite;

    [Header("Arm Settings")]
    [SerializeField] private float m_maxArmLength = 2.0f;
    [SerializeField] private float m_minArmLength = 0.2f;
    [SerializeField] private float m_elbowBendAngle = 30f;

    void Start()
    {
        if (m_root == null || m_role == null || m_target == null ||
            m_upperArmSprite == null || m_forearmSprite == null ||
            characterRoot == null)
        {
            Debug.LogError("Missing references in IKManager!");
            enabled = false;
        }
    }

    void Update()
    {
        UpdateArmIK();
    }

    void UpdateArmIK()
    {
        Vector3 rootPos = m_root.transform.position;
        Vector3 targetPos = m_target.transform.position;

        // Độ dài tới target
        float distanceToTarget = Vector3.Distance(rootPos, targetPos);
        distanceToTarget = Mathf.Clamp(distanceToTarget, m_minArmLength, m_maxArmLength);

        float upperArmLength = distanceToTarget * 0.45f;
        float forearmLength = distanceToTarget * 0.45f;

        // Hướng từ vai đến target
        Vector3 direction = (targetPos - rootPos).normalized;

        // --- Hướng cong ra ngoài dựa trên hướng nhân vật ---
        Vector3 perp = isLeftArm ? -characterRoot.right : characterRoot.right;
        perp.Normalize();

        // Offset khuỷu theo góc cong
        float elbowOffsetLength = Mathf.Tan(m_elbowBendAngle * Mathf.Deg2Rad) * (upperArmLength * 0.5f);
        Vector3 elbowOffset = perp * elbowOffsetLength;

        // Vị trí khuỷu
        Vector3 elbowPos = rootPos + direction * upperArmLength + elbowOffset;
        m_role.transform.position = elbowPos;

        // Update sprites
        if (m_upperArmSprite != null)
            UpdateSprite(m_upperArmSprite, rootPos, elbowPos, Vector3.Distance(elbowPos, rootPos));

        if (m_forearmSprite != null)
            UpdateSprite(m_forearmSprite, elbowPos, targetPos, Vector3.Distance(elbowPos, targetPos));
    }

    void UpdateSprite(SpriteRenderer sprite, Vector3 startPos, Vector3 endPos, float length)
    {
        sprite.transform.position = (startPos + endPos) * 0.5f;
        Vector3 dir = endPos - startPos;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        sprite.transform.rotation = Quaternion.Euler(0, 0, angle - 90f);

        Vector3 scale = sprite.transform.localScale;
        scale.y = 4*length / sprite.sprite.bounds.size.y;
        sprite.transform.localScale = scale;
    }
}
