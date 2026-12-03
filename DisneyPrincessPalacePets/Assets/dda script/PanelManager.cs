using UnityEngine;

public class PanelManager : MonoBehaviour
{
    public GameObject LoginPanel;
    public GameObject SignupPanel;
    public GameObject WelcomePanel;
    public GameObject GamePanel;
    public GameObject LogoutPanel;

    public void ShowLogin()
    {
        LoginPanel.SetActive(true);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        LogoutPanel.SetActive(false);
    }

    public void ShowSignup()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(true);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        LogoutPanel.SetActive(false);
    }

    public void ShowWelcome()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(true);
        GamePanel.SetActive(false);
        LogoutPanel.SetActive(false);
    }

    public void ShowGame()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(true);
        LogoutPanel.SetActive(false);
    }
    public void ShowLogout()
    {
        LoginPanel.SetActive(false);
        SignupPanel.SetActive(false);
        WelcomePanel.SetActive(false);
        GamePanel.SetActive(false);
        LogoutPanel.SetActive(true);
    }
}
