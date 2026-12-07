using UnityEngine;
using TMPro;

public class PetHunger : MonoBehaviour
{
    public bool isFull;
    public int lettuce;
    public int carrot;
    public int spinach;
    public TMP_Text lettuceText;
    public TMP_Text carrotText;
    public TMP_Text spinachText;
    public BarUI barUI;
    public int HungerCount = 0;
    public void Order()
    {
        lettuce = Random.Range(1, 4);
        UpdateLettuceText();
        Debug.Log("lettuce requirement: " + lettuce);
        carrot = Random.Range(1, 4);
        UpdateCarrotText();
        Debug.Log("carrot requirement: " + carrot);
        spinach = Random.Range(1, 4);
        UpdateSpinachText();
        Debug.Log("spinach requirement: " + spinach);
        isFull = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "lettuce")
        {
            lettuce -=1;
            UpdateLettuceText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "carrot")
        {
            carrot -=1;
            UpdateCarrotText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "spinach")
        {
            spinach -=1;
            UpdateSpinachText();
            Destroy(other.gameObject);

        }
        CheckRequirements();
    }

    void UpdateLettuceText()
    {
        if (lettuceText != null)
        {
            lettuceText.text = "x" + lettuce;
        }
    }

    void UpdateCarrotText()
    {
        if (carrotText != null)
        {
            carrotText.text = "x" + carrot;
        }
    }

    void UpdateSpinachText()
    {
        if (spinachText != null)
        {
            spinachText.text = "x" + spinach;
        }
    }

    void CheckRequirements()
    {
        if (lettuce <= 0)
        {
            Debug.Log("lettuce requirement met!");
        }
        if (carrot <= 0)
        {
            Debug.Log("carrot requirement met!");
        }
        if (spinach <= 0)
        {
            Debug.Log("spinach requirement met!");
        }

        if (lettuce <= 0 && carrot <= 0 && spinach <= 0)
        {
            Debug.Log("All requirements met! Pet is full!");
            isFull = true;
            barUI.slider.value += 25;
            HungerCount += 1;
        }
    }
    
}
