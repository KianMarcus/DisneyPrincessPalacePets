using UnityEngine;

public class PetMovement : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public float range = 2f;

    Vector3 target;



    void Start()
    {
        TargetLocation();
    }


    void Update()
    {   

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (transform.position == target)
            TargetLocation();      
    }

    public void TargetLocation()
    {
        target = new Vector3(Random.Range(-range, range), transform.position.y, Random.Range(-range, range));
        transform.LookAt(target);
    }


}
