using UnityEngine;

public class ButtonManager : MonoBehaviour
{   
    [SerializeField] AudioSource spawnfood;
    public GameObject carrotPrefab;
    public GameObject spinachPrefab;
    public GameObject lettucePrefab;
    public GameObject spongePrefab;
    public GameObject toyPrefab;
    public Transform cameraTransform;
    public float spawnDistance = 0.4f;

    // Buttons call these
    public void SpawnCarrot()
    {   
        spawnfood.Play();
        SpawnFood(carrotPrefab);

    }

    public void SpawnSpinach()
    {   
        spawnfood.Play();
        SpawnFood(spinachPrefab);
    }

    public void SpawnLettuce()
    {   
        spawnfood.Play();
        SpawnFood(lettucePrefab);
    }

    public void SpawnSponge()
    {   
        spawnfood.Play();
        SpawnFood(spongePrefab);
    }

    public void SpawnToy()
    {   
        spawnfood.Play();
        SpawnFood(toyPrefab);
    }


    void SpawnFood(GameObject food)
    {
        Vector3 spawnPosition = cameraTransform.position + cameraTransform.forward * spawnDistance;
       
        Instantiate(food, spawnPosition, Quaternion.identity);
        Debug.Log(food.name + " spawned");
    }
}