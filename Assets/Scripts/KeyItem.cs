using UnityEngine;
using UnityEngine.InputSystem;

public class KeyItem : MonoBehaviour
{
    public float rotateSpeed = 90f;
    public float bobHeight = 0.08f; 
    public float bobSpeed = 3f;
    public float minIntensity = 1.5f;
    public float maxIntensity = 4.5f;
    public float pulseSpeed = 5f;

    bool isPlayerNear = false;
    Vector3 startPos;
    Light sparkleLight;

    void Start()
    {
        startPos = transform.position;
        sparkleLight = GetComponentInChildren<Light>();
    }

    void Update()
    {
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World); 

        float newY = startPos.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);

        if (sparkleLight != null)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
            sparkleLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
        }

        if (isPlayerNear == true && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame == true)
        {
            SwingDoor.hasKey = true;
            if (CatMiniHUDController.instance != null) CatMiniHUDController.instance.OnKeyAcquired();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            isPlayerNear = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") == true)
        {
            isPlayerNear = false;
        }
    }
}