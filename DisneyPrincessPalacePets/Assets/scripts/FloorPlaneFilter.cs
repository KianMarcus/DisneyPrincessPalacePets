using UnityEngine;
using UnityEngine.XR.ARFoundation;

// keeps only one AR plane (the floor) switched on, and hides the extra stacked ones
// (out of syllabus: ARPlaneManager.trackables is the list of every plane AR has found)
public class FloorPlaneFilter : MonoBehaviour
{
    public ARPlaneManager planeManager;
    public bool locked = false; // true once the pet is placed, so the floor can't change under it

    ARPlane floor;

    void Update()
    {
        // ARCore merged our floor into another plane, so use that one
        if (floor != null && floor.subsumedBy != null)
        {
            floor = floor.subsumedBy;
        }

        // before the pet is placed (or if the floor was lost), use the biggest plane
        if (locked == false || floor == null)
        {
            FindBiggestPlane();
        }

        // only the floor stays on
        foreach (ARPlane plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(plane == floor);
        }
    }

    void FindBiggestPlane()
    {
        float biggestArea = 0f;

        foreach (ARPlane plane in planeManager.trackables)
        {
            float area = plane.size.x * plane.size.y;

            if (plane.subsumedBy == null && area > biggestArea)
            {
                biggestArea = area;
                floor = plane;
            }
        }
    }
}