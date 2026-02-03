using UnityEngine;
using System.Collections;

public class DeathCameraFall : MonoBehaviour
{
    public Transform cameraTransform;
    public float fallAngle = 70f;   // how much the camera tilts
    public float fallSpeed = 2f;

    public void PlayDeathFall()
    {
        StartCoroutine(FallRoutine());
    }

    IEnumerator FallRoutine()
    {
        float current = cameraTransform.localEulerAngles.z;
        float target = fallAngle;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * fallSpeed;
            cameraTransform.localRotation = Quaternion.Lerp(
                Quaternion.Euler(0, 0, current),
                Quaternion.Euler(0, 0, target),
                t
            );
            yield return null;
        }
    }
}
