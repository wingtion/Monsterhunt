using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MouseLook : MonoBehaviour
{
    public float mouseSensitivity = 0.6f;
    public Transform playerBody;
    private float xRotation = 0f;

    // WebGL mouse fix
#if UNITY_WEBGL
    private const float WEBGL_SENSITIVITY_MULTIPLIER = 0.5f;
#endif

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        xRotation = 0f;
        transform.localRotation = Quaternion.Euler(0f, 0f, 0f);

        // Load saved sensitivity
        if (PlayerPrefs.HasKey("MouseSensitivity"))
        {
            mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity");
        }
    }

    void Update()
    {
        // Skip mouse input if shop is open
        if (ShopManager.instance != null && ShopManager.instance.IsShopOpen())
            return;

        // Skip mouse input if time is scaled to 0 (game paused)
        if (Time.timeScale == 0f)
            return;

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Apply WebGL sensitivity reduction
#if UNITY_WEBGL
        mouseX *= WEBGL_SENSITIVITY_MULTIPLIER;
        mouseY *= WEBGL_SENSITIVITY_MULTIPLIER;
#endif

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        playerBody.Rotate(Vector3.up * mouseX);
    }

    public void AddRecoil(float recoilX, float recoilY)
    {
        float recoilMultiplier = 1.5f;
#if UNITY_WEBGL
        recoilMultiplier *= WEBGL_SENSITIVITY_MULTIPLIER;
#endif

        xRotation -= recoilY * mouseSensitivity * recoilMultiplier;
        playerBody.Rotate(Vector3.up * recoilX * mouseSensitivity * recoilMultiplier);
    }

    // New method to change sensitivity
    public void SetSensitivity(float newSensitivity)
    {
        mouseSensitivity = newSensitivity;
        PlayerPrefs.SetFloat("MouseSensitivity", newSensitivity);
        PlayerPrefs.Save();
    }
}