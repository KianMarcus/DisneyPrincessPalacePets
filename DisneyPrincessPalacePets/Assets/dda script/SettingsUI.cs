using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.ARFoundation; // needed for ARSession

// Buttons on the settings panel: save, logout and delete account
public class SettingsUI : MonoBehaviour
{
    // Signs the player out and goes back to the login scene
    public void Logout()
    {
        AuthManager.SignOut();
        Debug.Log("User signed out.");
        ResetAR();
        SceneManager.LoadScene("FinalGamerecovered");
    }

    // Deletes the saved progress and goes back to the login scene
    public void DeleteAccount()
    {
        AuthManager.DeletePlayer();
        Debug.Log("User account deleted.");
        ResetAR();
        SceneManager.LoadScene("FinalGamerecovered");
    }

    // forget all the old planes, so the next login scans the floor from scratch
    void ResetAR()
    {
        ARSession session = FindFirstObjectByType<ARSession>();
        if (session != null)
        {
            session.Reset();
        }
    }

    // Saves the level and task counts to Firebase (the game does not autosave)
    public void SavePetData()
    {
        AuthManager.SavePlayer();
        if (GameManager.instance != null)
            Debug.Log("Pet data saved: Level " + GameManager.instance.level);
    }
}