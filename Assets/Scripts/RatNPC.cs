using UnityEngine;

public class RatNPC : MonoBehaviour
{
    public static bool isRatCaughtInSession = false;

    public GameObject catTarget;
    public GameObject catchEffectPrefab;
    public GameObject keyPrefab;

    public float walkForce = 5f;
    public float runForce = 12f;
    public float warnDistance = 10f;
    public float fleeDistance = 5f;
    public float wallCheckDistance = 1.5f;
    public float turnCooldown = 0.8f;

    Rigidbody rb;
    Animator anim;
    bool isCaught = false;
    bool isAlert = false;

    Vector3 avoidDir;
    float avoidTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();

        if (catTarget == null)
        {
            catTarget = GameObject.FindWithTag("Player");
        }

        InvokeRepeating("PlaySniff", 1f, 3f);
    }

    void Update()
    {
        if (isCaught == true)
        {
            return;
        }

        if (catTarget != null)
        {
            float catDist = Vector3.Distance(transform.position, catTarget.transform.position);

            if (catDist <= fleeDistance)
            {
                isAlert = true;
                Vector3 moveDir = GetEscapeDirection();

                transform.LookAt(transform.position + moveDir);
                rb.AddForce(moveDir * runForce, ForceMode.Force);

                if (anim != null)
                {
                    anim.SetFloat("Speed", 4.0f);
                }
            }
            else if (catDist <= warnDistance)
            {
                isAlert = true;
                Vector3 moveDir = GetEscapeDirection();

                transform.LookAt(transform.position + moveDir);
                rb.AddForce(moveDir * walkForce, ForceMode.Force);

                if (anim != null)
                {
                    anim.SetFloat("Speed", 1.5f);
                }
            }
            else
            {
                isAlert = false;
                avoidTimer = 0f;

                if (anim != null)
                {
                    anim.SetFloat("Speed", 0f);
                }
            }
        }
    }

    Vector3 GetEscapeDirection()
    {
        if (avoidTimer > 0f)
        {
            avoidTimer -= Time.deltaTime;
            return avoidDir;
        }

        Vector3 baseDir = (transform.position - catTarget.transform.position).normalized;
        baseDir.y = 0;

        Vector3 rayStart = transform.position + Vector3.up * 0.2f;
        RaycastHit hit;

        if (Physics.Raycast(rayStart, baseDir, out hit, wallCheckDistance))
        {
            if (hit.collider.gameObject.CompareTag("Player") == false)
            {
                Vector3 rightDir = Quaternion.Euler(0, 90, 0) * baseDir;
                Vector3 leftDir = Quaternion.Euler(0, -90, 0) * baseDir;

                if (Physics.Raycast(rayStart, rightDir, wallCheckDistance) == false)
                {
                    avoidDir = rightDir;
                }
                else if (Physics.Raycast(rayStart, leftDir, wallCheckDistance) == false)
                {
                    avoidDir = leftDir;
                }
                else
                {
                    int randomSign = (Random.Range(0, 2) == 0) ? 1 : -1;
                    avoidDir = Quaternion.Euler(0, 135 * randomSign, 0) * baseDir;
                }

                avoidTimer = turnCooldown;
                return avoidDir;
            }
        }

        return baseDir;
    }

    void PlaySniff()
    {
        if (isCaught == true || isAlert == true)
        {
            return;
        }

        if (anim != null)
        {
            anim.SetTrigger("Sniff");
        }
    }

    public void CatchRat()
    {
        if (isCaught == true) return;

        isCaught = true;
        isRatCaughtInSession = true;
        CancelInvoke("PlaySniff");

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }

        if (anim != null)
        {
            anim.SetFloat("Speed", 0f);
        }

        if (catchEffectPrefab != null)
        {
            GameObject effect = Instantiate(catchEffectPrefab, transform.position + Vector3.up * 0.2f, Quaternion.identity);
            Destroy(effect, 1.5f);
        }

        if (keyPrefab != null)
        {
            Instantiate(keyPrefab, transform.position + Vector3.up * 0.3f, Quaternion.identity);
        }

        if (CatMiniHUDController.instance != null)
        {
            CatMiniHUDController.instance.OnRatCaught();
        }

        Destroy(gameObject, 1.0f);
    }
}