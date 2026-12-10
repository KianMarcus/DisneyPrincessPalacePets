using UnityEngine;

public class Sponge : MonoBehaviour
{
    public PetClean petClean; 

    void Start()
    {
        // the slot can only hold the prefab asset, so find the real pet in the scene
        // (out of syllabus: FindFirstObjectByType searches the scene for the first object with that script)
        petClean = FindFirstObjectByType<PetClean>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Germ")
        {
            Destroy(other.gameObject);   
            petClean.CleanGerm();       
        }
    }
}