using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;


public class ImageTracker : MonoBehaviour
{
    [SerializeField]
    private ARTrackedImageManager trackedImageManager;

    [SerializeField]
    private GameObject[] placeablePrefabs;

    private Dictionary<string, GameObject> spawnedPrefabs = new Dictionary<string, GameObject>();

    private Dictionary<GameObject, GameObject> spawnedObjects = new Dictionary<GameObject, GameObject>();

    private string[] someArray = new string[]{"Image1", "Image2", "Image3"};

    private void Start()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.AddListener(OnImageChanged);
            SetupPrefabs();
        }
    }

    void SetupPrefabs()
    {
        foreach (GameObject prefab in placeablePrefabs)
        {
            GameObject newPrefab = Instantiate(prefab);
            newPrefab.name = prefab.name;
            newPrefab.SetActive(false);
            spawnedPrefabs.Add(prefab.name, newPrefab);
            spawnedObjects.Add(newPrefab, prefab);
        }
    }

    void OnImageChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            UpdateImage(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateImage(trackedImage);
        }

        foreach (KeyValuePair<TrackableId, ARTrackedImage> lostObj in eventArgs.removed)
        {
            UpdateImage(lostObj.Value);
        }
    }

    void UpdateImage(ARTrackedImage trackedImage)
    {
        if (trackedImage != null)
        {
            // Only place content when the image is properly tracked
            if (trackedImage.trackingState == TrackingState.Tracking)
            {
                GameObject spawned = spawnedPrefabs[trackedImage.referenceImage.name];

                // CHANGED: only place it the first time (it stays hidden until it's placed)
                if (spawned.activeSelf == false)
                {
                    Debug.Log("Placing " + spawned.name);
                    GameObject original = spawnedObjects[spawned];

                    // put it on the image, using the prefab's position/rotation
                    spawned.transform.SetParent(trackedImage.transform);
                    spawned.transform.localPosition = original.transform.localPosition;
                    spawned.transform.localRotation = original.transform.localRotation;

                    // CHANGED: unparent so it stays in the world when the image is out of view
                    spawned.transform.SetParent(null);
                    spawned.SetActive(true);
                }
            }
            // CHANGED: removed the Limited/None part that hid the content when you looked away
        }
    }
}
