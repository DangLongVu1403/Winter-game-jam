using UnityEngine;

public class TopDownLegIK : MonoBehaviour
{
    [Header("Left Leg")]
    public Transform leftUpper;
    public Transform leftLower;
    public Transform leftFoot;

    [Header("Right Leg")]
    public Transform rightUpper;
    public Transform rightLower;
    public Transform rightFoot;

    [Header("Settings")]
    public float walkSpeed = 11f;       // tốc độ bước
    public float legLength = 0.1f;     // chiều dài tối đa
    public float baseLength = 0.05f;    // chiều dài khi đứng yên

    // Lưu chiều dài x gốc của từng phần
    private float leftUpperOriginalLength;
    private float leftLowerOriginalLength;
    private float rightUpperOriginalLength;
    private float rightLowerOriginalLength;

    private float walkCycle;
    private Quaternion movementRotation;
    [SerializeField] private PlayerMovement PlayerMovement;

    void Awake()
    {
        
    }

    void Start()
    {
        if (PlayerMovement == null)
            PlayerMovement = FindObjectOfType<PlayerMovement>();
        // Lưu chiều dài x gốc
        leftUpperOriginalLength = leftUpper.localScale.x;
        leftLowerOriginalLength = leftLower.localScale.x;
        rightUpperOriginalLength = rightUpper.localScale.x;
        rightLowerOriginalLength = rightLower.localScale.x;
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        //Vector3 movement = new Vector3(horizontal, vertical, 0);
        Vector3 movement = PlayerMovement.movement;

        if (movement.magnitude > 0.01f)
        {
            // di chuyển nhân vật
            //transform.Translate(movement * Time.deltaTime * walkSpeed, Space.World);

            // xoay cả nhân vật theo hướng di chuyển
            float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg - 90f;
            movementRotation = Quaternion.Euler(0, 0, angle);
            transform.rotation = movementRotation;

            // tăng chu kỳ đi bộ
            walkCycle += Time.deltaTime * walkSpeed;

            // sin dao động
            float anim = Mathf.Sin(walkCycle);

            // trái và phải ngược pha nhau
            float leftLen = Mathf.Lerp(baseLength, legLength, Mathf.Abs(anim));
            float rightLen = Mathf.Lerp(baseLength, legLength, Mathf.Abs(-anim));

            int leftDirection = anim >= 0 ? 1 : -1;
            int rightDirection = -leftDirection;

            // cập nhật chân trái
            ApplyLeg(leftUpper, leftLower, leftFoot, leftLen, leftDirection, leftUpperOriginalLength, leftLowerOriginalLength);

            // cập nhật chân phải
            ApplyLeg(rightUpper, rightLower, rightFoot, rightLen, rightDirection, rightUpperOriginalLength, rightLowerOriginalLength);
        }
        else
        {

            // đứng yên → chồng khít
            StackLeg(leftUpper, leftLower, leftFoot, leftUpperOriginalLength, leftLowerOriginalLength);
            StackLeg(rightUpper, rightLower, rightFoot, rightUpperOriginalLength, rightLowerOriginalLength);
            walkCycle = 0f;
        }
    }

    void ApplyLeg(Transform upper, Transform lower, Transform foot, float length, int direction, float upperOriginalX, float lowerOriginalX)
    {
        float fixedX = upper.localPosition.x;

        // upper
        upper.localPosition = new Vector3(fixedX, 0f, 0f);
        upper.localScale = new Vector3(upperOriginalX, length, 1f);
        //upper.localPosition = new Vector3(fixedX, (length - baseLength) * 0.5f * direction/2, 0f);

        // lower nối cuối upper
        Vector3 upperEnd = upper.localPosition + Vector3.up * length * direction/2;
        lower.localPosition = upperEnd;
        lower.localScale = new Vector3(lowerOriginalX, length, 1f);

        // foot cuối lower
        Vector3 lowerEnd = lower.localPosition + Vector3.up * length * direction/2;
        foot.localPosition = lowerEnd;
    }

    void StackLeg(Transform upper, Transform lower, Transform foot, float upperOriginalX, float lowerOriginalX)
    {
        float fixedX = upper.localPosition.x;
        Vector3 stackPos = new Vector3(fixedX, 0f, 0f);

        // giữ nguyên chiều dài x khi đứng yên
        upper.localPosition = stackPos;
        upper.localScale = new Vector3(upperOriginalX, baseLength, 1f);

        lower.localPosition = stackPos;
        lower.localScale = new Vector3(lowerOriginalX, baseLength, 1f);

        foot.localPosition = stackPos;
    }
}