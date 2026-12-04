using UnityEngine;

public class PanelManager : MonoBehaviour
{
    public GameObject LoginPanel;
    public GameObject SignupPanel;
    public GameObject WelcomePanel;
    public GameObject GamePanel;
    public GameObject SettingsPanel;

    public void ShowLogin()
    {
        LoginPanel.SetActive(true);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    public void ShowSignup()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(true);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    public void ShowWelcome()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(true);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(false);
    }

    public void ShowGame()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(true);
        SettingsPanel.SetActive(false);
    }
    public void ShowSettings()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        SettingsPanel.SetActive(true);
    }
}
