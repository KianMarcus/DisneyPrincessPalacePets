using UnityEngine;
using UnityEngine.XR.ARFoundation;


// Handles the cleaning task: spawns germs around the pet and checks when they are all cleaned
// Starts unticked in the Inspector, PetState turns it on when the pet is Dirty


public class PetClean : MonoBehaviour
{
    public GameObject germPrefab;

    // How far from the pet germs can spawn
    public float radius = 0.5f;
    public int germCount = 0;
    public int germsLeft = 5;
    // PetState reads this to know when the task is done
    public bool isClean = false;




    // Called by PetState when the pet becomes Dirty
    // Resets everything so a new set of germs can spawn
    public void MakeDirty()
    {
        germCount = 0;
        isClean = false;
        germsLeft = 5;
    }

    public void Update()
    {
        // Try to spawn one germ per frame until there are 5
        if (germCount < 5)
        {   
            //Randomise spawn
            float randomX = Random.Range(-radius, radius);
            float randomZ = Random.Range(-radius, radius);

            Vector3 spawnPosition = transform.position + new Vector3(randomX, 0f, randomZ);

            // shoot a short ray down at the spot to see what's under it
            // It starts 0.3 above the spot so it doesn't start below the floor

            RaycastHit hit;
            if (Physics.Raycast(spawnPosition + Vector3.up * 0.3f, Vector3.down, out hit, 0.6f))
            {
                // only spawn if it's an AR plane, so the sponge can reach the germ

                if (hit.collider.GetComponentInParent<ARPlane>() != null)
                {
                    Instantiate(germPrefab, spawnPosition, Quaternion.identity);
                    germCount += 1;
                }
            }
        }
    }


    // Called by the Sponge script each time a germ is wiped away
    public void CleanGerm()
    {
        germsLeft -= 1;
        //Check task done
        if (germsLeft <= 0)
        {
            isClean = true;
            Debug.Log("clean = true");


            GameManager.instance.cleanCount += 1;
        }
    }
}
