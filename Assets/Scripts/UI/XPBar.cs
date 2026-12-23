using UnityEngine;
using TMPro;

public class XPBar : MonoBehaviour {
    private SliderManager sliderManager;
    private TMP_Text lvText;

    void Start() {
        sliderManager = GetComponentInChildren<SliderManager>();
        lvText = GetComponentInChildren<TMP_Text>();

        sliderManager.SetMaxValue(10);
    }

    public void UpdateProgress(int level, int currentXp)
    {
        lvText.text = $"Lv.{level}";
        sliderManager.SetValue(currentXp);
    }
}
