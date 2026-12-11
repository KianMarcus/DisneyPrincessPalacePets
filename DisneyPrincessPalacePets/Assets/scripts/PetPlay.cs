using UnityEngine;
public class PetPlay : MonoBehaviour
{   
    [SerializeField] AudioSource hearteffect;
    public bool toyNear = false;
    public bool isEntertained = false;
    public ParticleSystem heartBurst;

    public int PlayCount = 0;
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Toy" && enabled == true)
        {
            toyNear = true;
            Debug.Log("Toy activated");
            heartBurst.Play();
            hearteffect.Play();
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

