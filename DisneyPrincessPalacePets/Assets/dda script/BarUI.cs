using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BarUI : MonoBehaviour
{
public Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.value = 0;
        slider.maxValue = 100;
    }

    // public void SetSliderValuePercentage(float percentage)
    // {
    //     slider.value += slider.maxValue * percentage;
    // } 

    private void BarFull()
    {
        if (slider.value >= slider.maxValue)
        {
            Debug.Log("Slider is full!");
            //TODO: WIN CODE
        }
    }
}
