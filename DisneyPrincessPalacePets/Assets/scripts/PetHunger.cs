using UnityEngine;
using TMPro;

// Handles the feeding task: picks what food the pet wants and checks when it is full
public class PetHunger : MonoBehaviour
{  
    [SerializeField] AudioSource eat;

    // PetState reads this to know when the task is done
    // Starts true so nothing is counted before the pet's first order

    public bool isFull = true;
    public int chicken;
    public int carrot;
    public int fish;
    public TMP_Text chickenText;
    public TMP_Text carrotText;
    public TMP_Text fishText;

    

    public GameObject foodBubble;
    
    // Hide the bubble until the pet is hungry
    // Out of syllabus: SetActive turns an object on or off
    void Start()
    {
        foodBubble.SetActive(false);
    }

    // Called by PetState when the pet becomes Hungry
    // Picks a new random order and shows it in the bubble
    public void Order()
    {
        chicken = Random.Range(1, 4);
        UpdateChickenText();
        Debug.Log("chicken requirement: " + chicken);
        carrot = Random.Range(1, 4);
        UpdateCarrotText();
        Debug.Log("carrot requirement: " + carrot);
        fish = Random.Range(1, 4);
        UpdateFishText();
        Debug.Log("fish requirement: " + fish);
        isFull = false;
        foodBubble.SetActive(true);
    }

    // Runs when something touches the pet
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "chicken")
        {
            chicken -=1;
            eat.Play();
            UpdateChickenText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "carrot")
        {
            carrot -=1;
            eat.Play();
            UpdateCarrotText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "fish")
        {
            fish -=1;
            eat.Play();
            UpdateFishText();
            Destroy(other.gameObject);

        }
        CheckRequirements();
    }

    //Update numbers in function
    void UpdateChickenText()
    {
        if (chickenText != null)
        {
            chickenText.text = "x" + chicken;
        }
    }

    void UpdateCarrotText()
    {
        if (carrotText != null)
        {
            carrotText.text = "x" + carrot;
        }
    }

    void UpdateFishText()
    {
        if (fishText != null)
        {
            fishText.text = "x" + fish;
        }
    }

    //Check if requirements to be full
    void CheckRequirements()
    {
        if (chicken <= 0)
        {
            Debug.Log("chicken requirement met!");
        }
        if (carrot <= 0)
        {
            Debug.Log("carrot requirement met!");
        }
        if (fish <= 0)
        {
            Debug.Log("fish requirement met!");
        }
        
        // All food eaten: the task is done

        if (chicken <= 0 && carrot <= 0 && fish <= 0 && isFull == false)
        {
            Debug.Log("All requirements met! Pet is full!");
            isFull = true;

            GameManager.instance.hungerCount += 1;
            foodBubble.SetActive(false);
        }
    }
    
}