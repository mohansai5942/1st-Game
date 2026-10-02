using UnityEngine;

public class PerformanceBootstrap : MonoBehaviour
{
    [Header("Laptop-safe target")]
    [Range(30,120)] public int targetFps = 60;
    public float shadowDistance = 35f;

    void Awake()
    {
        Application.targetFrameRate = targetFps;
        QualitySettings.vSyncCount = 0;
        QualitySettings.shadowDistance = shadowDistance;
        QualitySettings.shadowCascades = 0;
        QualitySettings.pixelLightCount = 1;
        QualitySettings.realtimeReflectionProbes = false;
        QualitySettings.realtimeGI = false;
        QualitySettings.billboardsFaceCameraPosition = true;

        if (Camera.main != null)
        {
            Camera.main.farClipPlane = 180f;
            Camera.main.allowHDR = false;
            Camera.main.allowMSAA = false;
        }
    }
}
