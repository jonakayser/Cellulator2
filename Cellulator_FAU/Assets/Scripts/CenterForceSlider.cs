using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CenterForceSlider : MonoBehaviour
{
    public Slider slider;

    public float sliderLimit = 1000f;

    // Start is called before the first frame update
    void Start()
    {
        // Ensure the slider starts at the correct value
        UpdateSliderPosition();

        // Add a listener to handle value changes
        slider.onValueChanged.AddListener(UpdateMainControlValue);
    }
void UpdateMainControlValue(float value)
    {
        MainControl.control.centerForce = value * sliderLimit;
    }

public void UpdateSliderPosition()
    {
        slider.value = MainControl.control.centerForce / sliderLimit;
    }
}
