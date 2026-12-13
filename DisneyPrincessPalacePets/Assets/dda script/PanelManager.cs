using UnityEngine;

// Switches between the UI panels, so only one panel shows at a time
public class PanelManager : MonoBehaviour
{
    // The panels it can switch between
    public GameObject LoginPanel;
    public GameObject SignupPanel;
    public GameObject WelcomePanel;
    public GameObject GamePanel;
    public GameObject SettingsPanel;

    // Each function shows one panel and hides all the others
    //Login screen
    public void ShowLogin()
    {
        LoginPanel.SetActive(true);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    //Signup screen
    public void ShowSignup()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(true);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    //Welcome screen
    public void ShowWelcome()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(true);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    //Game UI
    public void ShowGame()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(true);
        SettingsPanel.SetActive(false);
    }

    //Settins screen
    public void ShowSettings()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
}
