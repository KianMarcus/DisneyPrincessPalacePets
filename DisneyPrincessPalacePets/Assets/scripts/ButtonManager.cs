using UnityEngine;


// Spawns food, the sponge and the toy in front of the camera when the UI buttons are pressed

public class ButtonManager : MonoBehaviour
{   
    //sound played when food is spawned
    [SerializeField] AudioSource spawnfood;

    //spawned items
    public GameObject carrotPrefab;
    public GameObject spinachPrefab;
    public GameObject lettucePrefab;
    public GameObject spongePrefab;
    public GameObject toyPrefab;

    //ar camera where player looks
    public Transform cameraTransform;
    //distance from camera
    public float spawnDistance = 0.4f;
    //.
    // Food spawning functions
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

    //camera and spawning logicc
    void SpawnFood(GameObject food)
    {
        Vector3 spawnPosition = cameraTransform.position + cameraTransform.forward * spawnDistance;
       
        Instantiate(food, spawnPosition, Quaternion.identity);
        Debug.Log(food.name + " spawned");
    }
}