using UnityEngine;
using UnityEngine.UI;
using TMPro;

[ExecuteInEditMode]
public class LayoutMaxWidth : MonoBehaviour
{
    public float maxWidth = 710f;

    private TextMeshProUGUI textComponent;
    private LayoutElement layoutElement;

    void Awake()
    {
        textComponent = GetComponent<TextMeshProUGUI>();
        layoutElement = GetComponent<LayoutElement>();

        if (layoutElement == null)
            layoutElement = gameObject.AddComponent<LayoutElement>();
    }

    void Update()
    {
        if (textComponent == null || layoutElement == null) return;

        // Si el texto en una sola línea supera el máximo permitido...
        if (textComponent.preferredWidth > maxWidth)
        {
            // Forzamos al Layout a plantarse en el ancho máximo y activar el wrapping
            layoutElement.enabled = true;
            layoutElement.preferredWidth = maxWidth;
        }
        else
        {
            // Si es más chico, dejamos que el Content Size Fitter maneje la elasticidad real
            layoutElement.enabled = false;
        }
    }
}
