using UnityEngine;
using UnityEngine.UI;

// SliderManager must be attached to the same GameObject as its Slider.
[RequireComponent(typeof(Slider))]
public class SliderManager : MonoBehaviour {
    private Slider slider;

    // Cache this before other components' Start methods can configure the slider.
    void Awake() {
        slider = GetComponent<Slider>();
    }

    // Sliderの値を更新
    public void SetValue(int value) {
        // 値をSliderの範囲内に丸める
        int clamped = Mathf.Clamp(value, (int)slider.minValue, (int)slider.maxValue);

        slider.value = clamped;
    }

    public void SetMaxValue(int maxValue) {
        slider.maxValue = maxValue;
    }
}
