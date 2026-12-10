using UnityEngine;
using TMPro;

public class PetHunger : MonoBehaviour
{   [SerializeField] AudioSource spawnfood;
    [SerializeField] AudioSource eatchicken;
    [SerializeField] AudioSource eatcarrot;
    [SerializeField] AudioSource eatfish;
    public bool isFull = true;
    public int chicken;
    public int carrot;
    public int fish;
    public TMP_Text chickenText;
    public TMP_Text carrotText;
    public TMP_Text fishText;

    public int HungerCount = 0;

    public GameObject foodBubble;

    void Start()
    {
        foodBubble.SetActive(false);
    }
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

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "chicken")
        {
            chicken -=1;
            eatchicken.Play();
            UpdateChickenText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "carrot")
        {
            carrot -=1;
            eatcarrot.Play();
            UpdateCarrotText();
            Destroy(other.gameObject);

        }
        else if (other.gameObject.tag == "fish")
        {
            fish -=1;
            eatfish.Play();
            UpdateFishText();
            Destroy(other.gameObject);

        }
        CheckRequirements();
    }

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

        if (chicken <= 0 && carrot <= 0 && fish <= 0 && isFull == false)
        {
            Debug.Log("All requirements met! Pet is full!");
            isFull = true;

            HungerCount += 1;
            foodBubble.SetActive(false);
        }
    }
    
}