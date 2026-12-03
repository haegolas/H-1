using UnityEngine;
using UnityEngine.InputSystem;

// (Cat_05의 걷기, 달리기, 점프, LateUpdate 회전 보정, 애니메이터 통합 코드)
public class PlayerNewInput : MonoBehaviour
{
    public InputActionAsset IAA;
    public Transform cameraTransform;

    public float walkSpeed = 4.0f;    // 걷기 속도
    public float runSpeed = 7.0f;     // 달리기 속도
    public float jumpForce = 6.0f;    // 점프 힘
    public float rotateSpeed = 10.0f; // 방향 전환 부드러움

    public string walkParamName = "IsWalking"; // 걷기 (Bool)
    public string runParamName = "IsRunning";  // 달리기 (Bool)
    public string jumpParamName = "Jump";      // 점프 (Trigger)

    InputActionMap player;
    InputAction move;
    InputAction sprint;
    InputAction jump;
    Rigidbody rb;
    Animator anim;

    Vector2 currentMoveInput;
    bool isMovePressed;
    bool isRunPressed;
    bool jumpRequested;

    void OnEnable()
    {
        if (IAA != null) IAA.Enable();
    }

    void Start()
    {
        if (IAA != null)
        {
            player = IAA.FindActionMap("Player");
            if (player != null)
            {
                move = player.FindAction("Move");
                sprint = player.FindAction("Sprint");
                jump = player.FindAction("Jump");
            }
        }

        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();

        // 화면 떨림("두두두" 현상) 방지를 위한 물리 프레임 보간 설정
        if (rb != null)
        {
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }

        if (anim != null)
        {
            anim.applyRootMotion = false;
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        // 1. 이동 및 달리기 입력 읽기
        isMovePressed = move != null && move.IsPressed();
        isRunPressed = sprint != null && sprint.IsPressed();

        if (isMovePressed)
        {
            currentMoveInput = move.ReadValue<Vector2>();
            SetBoolParam(walkParamName, true);
            SetBoolParam(runParamName, isRunPressed);
        }
        else
        {
            currentMoveInput = Vector2.zero;
            SetBoolParam(walkParamName, false);
            SetBoolParam(runParamName, false);
        }

        // 2. 점프 입력 감지 및 애니메이션 실행
        if (jump != null && jump.WasPressedThisFrame() && IsGrounded())
        {
            jumpRequested = true;
            SetTriggerParam(jumpParamName);
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // 달리기 키를 누르면 runSpeed, 아니면 walkSpeed 적용
        if (isMovePressed)
        {
            float currentSpeed = isRunPressed ? runSpeed : walkSpeed;
            Vector3 moveDir = GetMoveDirection(currentMoveInput);
            Vector3 targetVel = moveDir * currentSpeed;
            targetVel.y = rb.linearVelocity.y;
            rb.linearVelocity = targetVel;
        }
        else
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
        }

        if (jumpRequested)
        {
            jumpRequested = false;
            Vector3 vel = rb.linearVelocity;
            if (vel.y < 0f) vel.y = 0f;
            rb.linearVelocity = vel;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void LateUpdate()
    {
        if (isMovePressed)
        {
            Vector3 moveDir = GetMoveDirection(currentMoveInput);
            if (moveDir != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotateSpeed * Time.deltaTime);
            }
        }
    }

    Vector3 GetMoveDirection(Vector2 input)
    {
        if (cameraTransform == null)
        {
            return new Vector3(input.x, 0f, input.y).normalized;
        }

        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        return (camForward * input.y + camRight * input.x).normalized;
    }

    // Animator에 해당 Bool 파라미터가 있을 때만 안전하게 실행
    void SetBoolParam(string paramName, bool value)
    {
        if (anim == null || string.IsNullOrEmpty(paramName)) return;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName && param.type == AnimatorControllerParameterType.Bool)
            {
                anim.SetBool(paramName, value);
                return;
            }
        }
    }

    // Animator에 해당 Trigger 파라미터가 있을 때만 안전하게 실행
    void SetTriggerParam(string paramName)
    {
        if (anim == null || string.IsNullOrEmpty(paramName)) return;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName && param.type == AnimatorControllerParameterType.Trigger)
            {
                anim.SetTrigger(paramName);
                return;
            }
        }
    }

    bool IsGrounded()
    {
        float scaleY = Mathf.Max(0.1f, transform.lossyScale.y);
        float radius = 0.08f * scaleY;
        Vector3 origin = transform.position + Vector3.up * (0.20f * scaleY);
        float maxDist = 0.22f * scaleY;

        RaycastHit[] hits = Physics.SphereCastAll(origin, radius, Vector3.down, maxDist, ~0, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit hit in hits)
        {
            if (hit.collider != null && !hit.collider.transform.IsChildOf(transform))
            {
                return true;
            }
        }
        return false;
    }
}