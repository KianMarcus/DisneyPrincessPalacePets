using UnityEngine;

// Goes on the sponge: removes germs when the sponge touches them


public class Sponge : MonoBehaviour
{   [SerializeField] AudioSource washing;
    public PetClean petClean; 
    // The pet's cleaning script, which counts the germs left

    void Start()
    {
        
        // The sponge is a prefab, so its slot can't link to the pet in the scene
        petClean = FindFirstObjectByType<PetClean>();
    }

    // Remove the germ, then tell PetClean that one is gone
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Germ")
        {
            Destroy(other.gameObject);   
            petClean.CleanGerm();       
            washing.Play();
        }
    }
}