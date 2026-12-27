using UnityEngine;
using UnityEngine.UI;
public class HealthBarText : MonoBehaviour
{
    public Health target;
    public Slider slider;
    void Start()
    {
        if (target) target.Changed += UpdateBar;
        if (target) UpdateBar(target.Current, target.maxHealth);
    }
    void UpdateBar(float current, float max)
    {
        if (slider) { slider.maxValue = max; slider.value = current; }
    }
    void OnDestroy() { if (target) target.Changed -= UpdateBar; }
}
