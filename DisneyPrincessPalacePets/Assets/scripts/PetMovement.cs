using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Makes the pet wander to random spots on the floor
// PetState turns this script on when the pet is Walking, and off in the other states

public class PetMovement : MonoBehaviour
{
    public float moveSpeed = 0.5f;
    public float range = 2f;

    Vector3 target;
    Vector3 startPosition; // where the pet was placed

    // Remember where the pet was placed, so it always wanders around that spo
    void Start()
    {
        startPosition = transform.position;
        TargetLocation();
    }

    //MoveTowards moves a little closer to the target each frame
    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        // Reached the spot, so pick a new one
        if (transform.position == target)
            TargetLocation();
    }

    public void TargetLocation()
    {
        // try up to 10 random spots, and only use one that has an AR plane under it
        for (int i = 0; i < 10; i++)
        {
            Vector3 spot = startPosition + new Vector3(Random.Range(-range, range), 0, Random.Range(-range, range));

            if (IsOnPlane(spot))
            {
                target = spot;
                transform.forward = target - transform.position; // face where it's walking
                return;
            }
        }

        // no good spot found this time: stay put, and try again next frame
        target = transform.position;
    }

    bool IsOnPlane(Vector3 spot)
    {
        // shoot a short ray down from just above the spot
        RaycastHit hit;
        if (Physics.Raycast(spot + Vector3.up * 0.3f, Vector3.down, out hit, 0.6f))
        {
            // only count AR planes, not the pet itself, food or toys
            if (hit.collider.GetComponentInParent<ARPlane>() != null)
            {
                return true;
            }
        }
        return false;
    }
}