
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MeasurementUI : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private MeasurementController controller;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private Button clearButton;

    private const string HighlightColor = "#51E3B2";

    private void Awake()
    {
        if (instructionText != null)
            instructionText.richText = true;
    }

    private void OnEnable()
    {
        if (clearButton != null)
            clearButton.onClick.AddListener(ClearMeasurement);
    }

    private void OnDisable()
    {
        if (clearButton != null)
            clearButton.onClick.RemoveListener(ClearMeasurement);
    }

    private void Update()
    {
        UpdateInterface();
    }

    private void UpdateInterface()
    {
        if (controller == null)
            return;

        if (!controller.HasFirstPoint)
        {
            if (instructionText != null)
            {
                instructionText.text =
                    "Aponte para uma superfície " +
                    $"<color={HighlightColor}>plana e estável</color>\n" +
                    "Toque para marcar o primeiro ponto";
            }

            if (distanceText != null)
                distanceText.text = "0,0 cm";
        }
        else if (!controller.HasSecondPoint)
        {
            if (instructionText != null)
                instructionText.text =
                    "Primeiro ponto marcado. Aponte para o segundo ponto";

            if (distanceText != null)
                distanceText.text = "0,0 cm";
        }
        else
        {
            if (instructionText != null)
                instructionText.text = "Medição concluída";

            if (distanceText != null)
            {
                distanceText.text =
                controller.DistanceInCentimeters.ToString(
                "F1",
                CultureInfo.GetCultureInfo("pt-BR")) + " <color=#51E3B2>cm</color>";
            }
        }
    }

    private void ClearMeasurement()
    {
        if (controller != null)
            controller.ClearMeasurement();
    }
}
