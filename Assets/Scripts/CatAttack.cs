using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CatAttack : MonoBehaviour
{
    public float attackRange = 2.0f;
    public float attackRadius = 0.6f;
    Animator anim;
    public static float attackBlockTimer = 0f;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (attackBlockTimer > 0f)
        {
            attackBlockTimer -= Time.deltaTime;
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame == true)
        {
            if (anim != null)
            {
                anim.SetTrigger("AttackL");
            }
            CheckRatHit();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame == true)
        {
            if (anim != null)
            {
                anim.SetTrigger("AttackR");
            }
            CheckRatHit();
        }
    }

    void CheckRatHit()
    {
        Vector3 rayOrigin = transform.position + Vector3.up * 0.15f;
        RaycastHit hit;

        if (Physics.SphereCast(rayOrigin, attackRadius, transform.forward, out hit, attackRange))
        {
            RatNPC rat = hit.collider.GetComponentInParent<RatNPC>();
            if (rat != null)
            {
                rat.CatchRat();
            }
        }
    }
}