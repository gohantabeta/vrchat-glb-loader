using UdonSharp;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class ScaleController : UdonSharpBehaviour
{
    public HierarchyManager hierarchyManager;
    public ShowAssetInfo showAssetInfo;
    public Slider slider;

    const float minScale = 0.1f;
    const float maxScale = 10f;
    const float defaultScale = 1f;

    private void Reset()
    {
        slider = GetComponent<Slider>();
        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = Mathf.InverseLerp(minScale, maxScale, defaultScale);
        }
    }

    private void Start()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = Mathf.InverseLerp(minScale, maxScale, defaultScale);
        }

        ApplyScale();
    }

    public void OnSliderValueChanged(float value)
    {
        ApplyScale();
    }

    public void ApplyScale()
    {
        if (slider == null)
        {
            return;
        }

        float normalizedValue = Mathf.Clamp01(slider.value);
        float scale = Mathf.Lerp(minScale, maxScale, normalizedValue);

        if (hierarchyManager != null)
        {
            hierarchyManager.SetScale(scale);
        }

        if (showAssetInfo != null)
        {
            showAssetInfo.UpdateScaleDisplay(scale);
        }
    }

    public void SetScaleNormalized(float normalizedValue)
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (slider != null)
        {
            slider.value = Mathf.Clamp01(normalizedValue);
        }

        ApplyScale();
    }

    public void SetScale(float scale)
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (slider != null)
        {
            float normalizedValue = Mathf.InverseLerp(minScale, maxScale, Mathf.Clamp(scale, minScale, maxScale));
            slider.value = normalizedValue;
        }

        ApplyScale();
    }

    public void ResetScale()
    {
        if (slider == null)
        {
            slider = GetComponent<Slider>();
        }

        if (slider != null)
        {
            slider.value = Mathf.InverseLerp(minScale, maxScale, defaultScale);
        }

        ApplyScale();
    }
}
