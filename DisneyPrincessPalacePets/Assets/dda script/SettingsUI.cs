using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation; // needed for ARSession

public class SettingsUI : MonoBehaviour
{
    public void Logout()
    {
        AuthManager.SignOut();
        Debug.Log("User signed out.");
        ResetAR();
        SceneManager.LoadScene("FinalGamerecovered");
    }

    public void DeleteAccount()
    {
        AuthManager.DeletePlayer();
        Debug.Log("User account deleted.");
        ResetAR();
        SceneManager.LoadScene("FinalGamerecovered");
    }

    // forget all the old planes, so the next login scans the floor from scratch
    // (out of syllabus: ARSession.Reset clears everything AR has detected)
    void ResetAR()
    {
        ARSession session = FindFirstObjectByType<ARSession>();
        if (session != null)
        {
            session.Reset();
        }
    }

    public void SavePetData()
    {
        AuthManager.SavePlayer();
        if (GameManager.instance != null)
            Debug.Log("Pet data saved: Level " + GameManager.instance.level);
    }
}