using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PetClean : MonoBehaviour
{
    public GameObject germPrefab;
    public float radius = 0.5f;
    public int germCount = 0;
    public int germsLeft = 5;
    public bool isClean = false;




    
    public void MakeDirty()
    {
        germCount = 0;
        isClean = false;
        germsLeft = 5;
    }

    public void Update()
    {
        if (germCount < 5)
        {
            float randomX = Random.Range(-radius, radius);
            float randomZ = Random.Range(-radius, radius);

            Vector3 spawnPosition = transform.position + new Vector3(randomX, 0f, randomZ);

            // shoot a short ray down at the spot to see what's under it
            RaycastHit hit;
            if (Physics.Raycast(spawnPosition + Vector3.up * 0.3f, Vector3.down, out hit, 0.6f))
            {
                // only spawn if it's an AR plane, so the sponge can reach the germ
                // (out of syllabus: GetComponentInParent looks for a script on the object or its parents)
                if (hit.collider.GetComponentInParent<ARPlane>() != null)
                {
                    Instantiate(germPrefab, spawnPosition, Quaternion.identity);
                    germCount += 1;
                }
            }
        }
    }


    public void CleanGerm()
    {
        germsLeft -= 1;
        if (germsLeft <= 0)
        {
            isClean = true;
            Debug.Log("clean = true");


            GameManager.instance.cleanCount += 1;
        }
    }
}
