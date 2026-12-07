
using UnityEngine;

public class MeasurementVisualController : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private MeasurementController controller;
    [SerializeField] private ReticleRaycaster raycaster;
    [SerializeField] private Transform firstPointMarker;
    [SerializeField] private Transform secondPointMarker;
    [SerializeField] private LineRenderer measurementLine;

    private void Awake()
    {
        if (measurementLine == null)
            measurementLine = GetComponentInChildren<LineRenderer>(true);

        if (controller == null ||
            raycaster == null ||
            firstPointMarker == null ||
            secondPointMarker == null ||
            measurementLine == null)
        {
            Debug.LogError(
                "MeasurementVisualController: verifique as referências no Inspector.",
                this
            );

            enabled = false;
            return;
        }

        HideVisuals();
    }

    private void Update()
    {
        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        firstPointMarker.gameObject.SetActive(controller.HasFirstPoint);

        if (controller.HasFirstPoint)
            firstPointMarker.position = controller.FirstPoint;

        secondPointMarker.gameObject.SetActive(controller.HasSecondPoint);

        if (controller.HasSecondPoint)
        {
            secondPointMarker.position = controller.SecondPoint;

            ShowLine(controller.FirstPoint, controller.SecondPoint);
        }
        else if (controller.HasFirstPoint && raycaster.HasSurface)
        {
            ShowLine(controller.FirstPoint, raycaster.SurfacePosition);
        }
        else
        {
            HideLine();
        }
    }

    private void ShowLine(Vector3 start, Vector3 end)
    {
        measurementLine.gameObject.SetActive(true);
        measurementLine.enabled = true;

        measurementLine.SetPosition(0, start);
        measurementLine.SetPosition(1, end);
    }

    private void HideLine()
    {
        measurementLine.enabled = false;
        measurementLine.gameObject.SetActive(false);
    }

    private void HideVisuals()
    {
        firstPointMarker.gameObject.SetActive(false);
        secondPointMarker.gameObject.SetActive(false);

        HideLine();
    }
}
