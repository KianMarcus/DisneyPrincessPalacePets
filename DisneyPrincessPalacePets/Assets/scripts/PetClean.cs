using UnityEngine;

public class PetClean : MonoBehaviour
{
    public GameObject germPrefab;
    public float radius = 2f;
    public int germCount = 0;
    public int germsLeft = 5;
    public bool isClean = false;

    public int CleanCount = 0;

    void Start()
    {
        germCount = 0;
        CleanCount = 0;
    }
    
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

            GameObject spawnedGerm = Instantiate(germPrefab, spawnPosition, Quaternion.identity);

            germCount += 1;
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
