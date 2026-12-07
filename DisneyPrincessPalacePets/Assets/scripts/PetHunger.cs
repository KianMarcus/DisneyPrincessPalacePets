using UnityEngine;

public class PetHunger : MonoBehaviour
{
    public bool isFull;
    public int lettuce;
    public int carrot;
    public int spinach;
    public BarUI barUI;
    public int HungerCount = 0;
    public void Order()
    {
        lettuce = Random.Range(1, 4);
        Debug.Log("lettuce requirement: " + lettuce);
        carrot = Random.Range(1, 4);
        Debug.Log("carrot requirement: " + carrot);
        spinach = Random.Range(1, 4);
        Debug.Log("spinach requirement: " + spinach);
        isFull = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "lettuce")
        {
            lettuce -=1;
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "carrot")
        {
            carrot -=1;
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "spinach")
        {
            spinach -=1;
            Destroy(other.gameObject);

        }
        CheckRequirements();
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
