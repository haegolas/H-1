using UnityEngine;

public class FloatingPlatform : MonoBehaviour
{
    public bool moveVertical = false;
    public bool moveForwardBackward = false;
    public float moveDistance = 4.5f;

    public bool moveCircular = true;
    public bool circularVertical = false;
    public float circleRadius = 3.0f;

    public float floatSpeed = 1f;
    public float startPhaseOffset = 0f; // 여러 발판을 배치할 때 각도(라디안) 차이용

    Vector3 startPos;
    Vector3 lastPos;
    Rigidbody rb;

    Transform passengerTransform;
    Rigidbody passengerRb;
    CharacterController passengerCC;

    void Start()
    {
        startPos = transform.position;
        lastPos = startPos;

        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        float angle = (Time.time * floatSpeed) + startPhaseOffset;
        Vector3 targetPos = startPos;

        if (moveCircular)
        {
            float offsetA = Mathf.Cos(angle) * circleRadius;
            float offsetB = Mathf.Sin(angle) * circleRadius;
            
            if (circularVertical)
            {
                targetPos += (transform.forward * offsetA) + (Vector3.up * offsetB);
            }
            else
            {
                targetPos += (transform.right * offsetA) + (transform.forward * offsetB);
            }
        }
        else
        {
            float wave = Mathf.Sin(angle) * moveDistance;

            if (moveVertical)
            {
                targetPos += Vector3.up * wave;
            }

            if (moveForwardBackward)
            {
                targetPos += transform.forward * wave;
            }
        }

        Vector3 deltaMove = targetPos - lastPos;
        lastPos = targetPos;

        rb.MovePosition(targetPos);

        // 고양이가 발판의 수평 이동량(X, Z)을 발판과 동일한 보간 주기로 따라가도록 동기화
        Vector3 horizontalDelta = new Vector3(deltaMove.x, 0f, deltaMove.z);
        if (passengerTransform != null && horizontalDelta.sqrMagnitude > 0f)
        {
            if (passengerCC != null && passengerCC.enabled)
            {
                passengerCC.Move(horizontalDelta);
            }
            else if (passengerRb != null)
            {
                passengerRb.MovePosition(passengerRb.position + horizontalDelta);
            }
            else
            {
                passengerTransform.position += horizontalDelta;
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.transform.position.y >= transform.position.y - 0.1f)
            {
                passengerTransform = collision.transform;
                passengerRb = collision.gameObject.GetComponent<Rigidbody>();
                passengerCC = collision.gameObject.GetComponent<CharacterController>();
            }
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.transform == passengerTransform)
        {
            passengerTransform = null;
            passengerRb = null;
            passengerCC = null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            passengerTransform = other.transform;
            passengerRb = other.GetComponent<Rigidbody>();
            passengerCC = other.GetComponent<CharacterController>();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && other.transform == passengerTransform)
        {
            passengerTransform = null;
            passengerRb = null;
            passengerCC = null;
        }
    }
}