using System.Collections;
using UnityEngine;

public class DisappearingPlatform : MonoBehaviour
{
    public float disappearDelay = 0.8f;
    public float respawnDelay = 2.5f;
    public float shakeAmount = 0.05f;
    public float shakeSpeed = 50f;
    bool isTriggered = false;
    Renderer[] renderers;
    Collider[] colliders;
    Vector3 originalLocalPos;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        colliders = GetComponentsInChildren<Collider>();
    }

    void OnEnable()
    {
        isTriggered = false;
        SetPlatformVisible(true);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isTriggered && collision.gameObject.CompareTag("Player"))
        {
            if (collision.contacts.Length > 0 && collision.contacts[0].normal.y < -0.5f)
            {
                StartCoroutine(DisappearRoutine());
            }
        }
    }

    // 만약 Trigger 콜라이더로 감지하는 방식일 경우를 대비한 보조 처리
    void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player"))
        {
            StartCoroutine(DisappearRoutine());
        }
    }

    IEnumerator DisappearRoutine()
    {
        isTriggered = true;
        originalLocalPos = transform.localPosition;

        float timer = 0f;
        while (timer < disappearDelay)
        {
            float offsetX = Mathf.Sin(Time.time * shakeSpeed) * shakeAmount;
            float offsetZ = Mathf.Cos(Time.time * shakeSpeed) * shakeAmount;
            transform.localPosition = originalLocalPos + new Vector3(offsetX, 0f, offsetZ);

            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPos;
        SetPlatformVisible(false);

        yield return new WaitForSeconds(respawnDelay);

        SetPlatformVisible(true);
        isTriggered = false;
    }

    void SetPlatformVisible(bool visible)
    {
        if (renderers != null)
        {
            foreach (Renderer r in renderers)
            {
                if (r != null) r.enabled = visible;
            }
        }

        if (colliders != null)
        {
            foreach (Collider c in colliders)
            {
                if (c != null) c.enabled = visible;
            }
        }
    }
}