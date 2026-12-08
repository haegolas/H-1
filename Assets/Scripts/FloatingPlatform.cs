using UnityEngine;

public class FloatingPlatform : MonoBehaviour
{
    public bool moveVertical = true;
    public bool moveForwardBackward = false;

    public float moveDistance = 4.5f;
    public float floatSpeed = 1f;
    public float startPhaseOffset = 0f;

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
        float wave = Mathf.Sin((Time.time * floatSpeed) + startPhaseOffset) * moveDistance;

        Vector3 targetPos = startPos;

        if (moveVertical)
        {
            targetPos += Vector3.up * wave;
        }

        if (moveForwardBackward)
        {
            targetPos += transform.forward * wave;
        }

        Vector3 deltaMove = targetPos - lastPos;
        lastPos = targetPos;

        rb.MovePosition(targetPos);

        Vector3 horizontalDelta = new Vector3(deltaMove.x, 0f, deltaMove.z);
        if (passengerTransform != null && horizontalDelta.sqrMagnitude > 0f)
        {
            if (passengerCC != null && passengerCC.enabled)
            {
                passengerCC.Move(horizontalDelta);
            }
            else if (passengerRb != null)
            {
                passengerRb.position += horizontalDelta;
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