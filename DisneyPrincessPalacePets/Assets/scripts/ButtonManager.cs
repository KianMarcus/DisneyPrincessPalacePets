using UnityEngine;

public class ButtonManager : MonoBehaviour
{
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
        SpawnFood(carrotPrefab);
    }

    public void SpawnSpinach()
    {
        SpawnFood(spinachPrefab);
    }

    public void SpawnLettuce()
    {
        SpawnFood(lettucePrefab);
    }

    public void SpawnSponge()
    {
        SpawnFood(spongePrefab);
    }

    public void SpawnToy()
    {
        SpawnFood(toyPrefab);
    }


    void SpawnFood(GameObject food)
    {
        Vector3 spawnPosition = cameraTransform.position + cameraTransform.forward * spawnDistance;
       
        Instantiate(food, spawnPosition, Quaternion.identity);
        Debug.Log(food.name + " spawned");
    }
}