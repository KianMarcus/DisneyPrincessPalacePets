using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsUI : MonoBehaviour
{
    public void Logout()
    {
        AuthManager.SignOut();
        Debug.Log("User signed out.");
        SceneManager.LoadScene("FinalGamerecovered");
    }


    public void DeleteAccount()
    {
        AuthManager.DeletePlayer();
        Debug.Log("User account deleted.");
        SceneManager.LoadScene("FinalGamerecovered");
    }

    public void SavePetData()
    {
        AuthManager.SavePlayer();
        if (GameManager.instance != null)
            Debug.Log("Pet data saved: Level " + GameManager.instance.level);
    }
}
