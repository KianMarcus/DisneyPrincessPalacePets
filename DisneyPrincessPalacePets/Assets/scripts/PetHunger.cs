using UnityEngine;

public class PetHunger : MonoBehaviour
{
    public bool isFull;
    public int chicken;
    public int fish;
    public int egg;

    public void Order()
    {
        chicken = Random.Range(1, 6);
        fish = Random.Range(1, 6);
        egg = Random.Range(1, 6);
        isFull = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Chicken")
        {
            chicken -=1;
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "Fish")
        {
            fish -=1;
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "Egg")
        {
            egg -=1;
            Destroy(other.gameObject);

        }
        CheckRequirements();
    }

    void CheckRequirements()
    {
        if (chicken <= 0)
        {
            Debug.Log("Chicken requirement met!");
        }
        if (fish <= 0)
        {
            Debug.Log("Fish requirement met!");
        }
        if (egg <= 0)
        {
            Debug.Log("Egg requirement met!");
        }

        if (chicken <= 0 && fish <= 0 && egg <= 0)
        {
            Debug.Log("All requirements met! Pet is full!");
            isFull = true;
        }
    }
    
}
