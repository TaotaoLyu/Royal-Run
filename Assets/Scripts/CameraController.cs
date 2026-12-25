using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] ParticleSystem particleSystem;
    [SerializeField] float minFov = 35f;
    [SerializeField] float maxFov = 85f;
    [SerializeField] float zoomDuration = 0.35f;
    [SerializeField] float zoomSpeedModifer = 5f;
    CinemachineCamera cinemachineCamera;
    private Coroutine fovCoroutine;
    private float targetFov;


    void Awake()
    {
        cinemachineCamera = GetComponent<CinemachineCamera>();
        targetFov = cinemachineCamera.Lens.FieldOfView;
    }

    public void ChangeCameraFov(float speedAmount)
    {
        targetFov = Mathf.Clamp(
            targetFov + speedAmount * zoomSpeedModifer,
            minFov,
            maxFov
        );

        if (fovCoroutine != null)
        {
            StopCoroutine(fovCoroutine);
        }

        fovCoroutine = StartCoroutine(ChangeFovRoutine());

        if(speedAmount>0)
            particleSystem.Play();
    }

    IEnumerator ChangeFovRoutine()
    {
        float elapsedTime = 0f;
        float startFov = cinemachineCamera.Lens.FieldOfView;

        while (elapsedTime < zoomDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / zoomDuration;

            cinemachineCamera.Lens.FieldOfView =
                Mathf.Lerp(startFov, targetFov, t);

            yield return null;
        }

        cinemachineCamera.Lens.FieldOfView = targetFov;
        fovCoroutine = null;
    }
}
