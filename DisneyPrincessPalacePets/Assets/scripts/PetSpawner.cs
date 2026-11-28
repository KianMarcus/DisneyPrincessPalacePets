using UnityEngine;

public class PetSpawner : MonoBehaviour
{
    public GameObject petPrefab;

    public void SpawnPet()
    {
        Instantiate(petPrefab, transform.position, Quaternion.identity);
    }
}