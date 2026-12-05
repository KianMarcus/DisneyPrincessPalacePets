using UnityEngine;

public class Sponge : MonoBehaviour
{
    public PetClean petClean; 


    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Germ")
        {
            Destroy(other.gameObject);   
            petClean.CleanGerm();       
        }
    }
}