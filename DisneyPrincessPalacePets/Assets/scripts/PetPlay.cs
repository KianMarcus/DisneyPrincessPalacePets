using UnityEngine;

public class PetPlay : MonoBehaviour
{
    public bool toyNear = false;
    public bool isEntertained = false;
    public ParticleSystem heartBurst;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Toy" && enabled == true)
        {
            toyNear = true;
            Debug.Log("Toy activated");
            heartBurst.Play();
            Destroy(other.gameObject);
            isEntertained = true;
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

