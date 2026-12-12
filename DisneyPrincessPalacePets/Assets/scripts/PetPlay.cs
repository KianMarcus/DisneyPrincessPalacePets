using UnityEngine;

// Handles the playing task: the pet is entertained when a toy comes near it
// Starts unticked in the Inspector, PetState turns it on when the pet is Bored

public class PetPlay : MonoBehaviour
{   
    //[SerializeField] AudioSource hearteffect;
    public bool toyNear = false;
    // PetState reads this to know when the task is done, then sets it back to false
    public bool isEntertained = false;
    public ParticleSystem heartBurst;

    //Collider trigger
    // "enabled" makes sure toys only count when the pet is Bored
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Toy" && enabled == true)
        {
            toyNear = true;
            Debug.Log("Toy activated");
            heartBurst.Play();
            // hearteffect.Play();
            Destroy(other.gameObject);
            isEntertained = true;

            GameManager.instance.playCount += 1;
        }
    }


    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Toy")
        {
            toyNear = false;
            Debug.Log("Toy deactivated");
        }
    }
}

