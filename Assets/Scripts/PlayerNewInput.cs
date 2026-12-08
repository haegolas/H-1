using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerNewInput : MonoBehaviour
{
    public InputActionAsset IAA;
    public Transform cameraTransform;

    public float walkSpeed = 4.0f;    
    public float runSpeed = 7.0f;     
    public float jumpForce = 6.0f;    
    public float rotateSpeed = 10.0f; 

    public string walkParamName = "IsWalking"; 
    public string runParamName = "IsRunning";  
    public string jumpParamName = "Jump";      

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

        if (jump != null && jump.WasPressedThisFrame() && IsGrounded())
        {
            jumpRequested = true;
            SetTriggerParam(jumpParamName);
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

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