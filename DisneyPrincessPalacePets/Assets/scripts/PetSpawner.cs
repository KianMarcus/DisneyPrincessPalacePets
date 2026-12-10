using UnityEngine;

public class PetSpawner : MonoBehaviour
{   
    [SerializeField] AudioSource spawning;
    public GameObject petPrefab;

    public void SpawnPet()
    {   
        spawning.Play();
        Instantiate(petPrefab, transform.position, Quaternion.identity);
    }
}