
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class MeasurementController : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private ReticleRaycaster raycaster;

    [Header("Estado da medição")]
    public bool HasFirstPoint { get; private set; }
    public bool HasSecondPoint { get; private set; }

    public Vector3 FirstPoint { get; private set; }
    public Vector3 SecondPoint { get; private set; }

    public float DistanceInCentimeters { get; private set; }

    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    void Update()
    {
        CheckTouch();
    }

    private void CheckTouch()
    {
        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (!touch.press.wasPressedThisFrame)
            return;

        Vector2 touchPosition = touch.position.ReadValue();

        // Impede que toques na interface registrem pontos.
        if (IsTouchOverUI(touchPosition))
            return;

        // Só registra pontos quando existe uma superfície detectada.
        if (raycaster == null || !raycaster.HasSurface)
            return;

        RegisterMeasurementPoint(raycaster.SurfacePosition);
    }

    private bool IsTouchOverUI(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData = new PointerEventData(EventSystem.current);
        pointerData.position = position;

        uiHits.Clear();
        EventSystem.current.RaycastAll(pointerData, uiHits);

        return uiHits.Count > 0;
    }

    private void RegisterMeasurementPoint(Vector3 position)
    {
        if (!HasFirstPoint)
        {
            FirstPoint = position;
            HasFirstPoint = true;

            Debug.Log("Primeiro ponto registrado: " + FirstPoint);
            return;
        }

        if (!HasSecondPoint)
        {
            SecondPoint = position;
            HasSecondPoint = true;

            DistanceInCentimeters =
                Vector3.Distance(FirstPoint, SecondPoint) * 100f;

            Debug.Log("Segundo ponto registrado: " + SecondPoint);
            Debug.Log("Distância: " + DistanceInCentimeters.ToString("F1") + " cm");
        }
    }

    public void ClearMeasurement()
    {
        HasFirstPoint = false;
        HasSecondPoint = false;

        FirstPoint = Vector3.zero;
        SecondPoint = Vector3.zero;

        DistanceInCentimeters = 0f;

        Debug.Log("Medição limpa.");
    }
}
