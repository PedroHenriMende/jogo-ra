using UnityEngine;
using UnityEngine.UI;

public class ReticleUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private ReticleRaycaster raycaster;
    [SerializeField] private Image reticleImage;
    [SerializeField] private Image reticleHorizontal;
    [SerializeField] private Image[] reticleCorners;

    [Header("Cores")]
    [SerializeField] private Color noSurfaceColor = Color.white;
    [SerializeField] private Color surfaceDetectedColor = Color.green;

    void Update()
    {
        UpdateReticleColor();
    }

    private void UpdateReticleColor()
    {
        if (raycaster == null)
            return;

        Color currentColor = raycaster.HasSurface
            ? surfaceDetectedColor
            : noSurfaceColor;

        if (reticleImage != null)
            reticleImage.color = currentColor;

        if (reticleHorizontal != null)
            reticleHorizontal.color = currentColor;

        if (reticleCorners != null)
        {
            foreach (Image corner in reticleCorners)
            {
                if (corner != null)
                    corner.color = currentColor;
            }
        }
    }
}
