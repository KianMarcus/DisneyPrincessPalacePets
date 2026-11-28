using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RetroAuthController : MonoBehaviour
{
    [Header("Panels")]
    public GameObject loginPanel;
    public GameObject signupPanel;

    [Header("Login TMP InputFields")]
    public TMP_InputField loginUsernameInput;
    public TMP_InputField loginPasswordInput;
    public Button loginSubmitButton;

    [Header("Signup TMP InputFields")]
    public TMP_InputField signupUsernameInput;
    public TMP_InputField signupEmailInput;
    public TMP_InputField signupPasswordInput;
    public TMP_InputField signupConfirmPasswordInput;
    public Button signupSubmitButton;

    private void Start()
    {
        if (loginSubmitButton != null)
            loginSubmitButton.onClick.AddListener(OnLoginClicked);
        if (signupSubmitButton != null)
            signupSubmitButton.onClick.AddListener(OnSignupClicked);
    }

    public void ShowLoginPanel()
    {
        signupPanel.SetActive(false);
        loginPanel.SetActive(true);
    }

    public void ShowSignupPanel()
    {
        loginPanel.SetActive(false);
        signupPanel.SetActive(true);
    }

    private void OnLoginClicked()
    {
        string user = loginUsernameInput.text.Trim();
        string pass = loginPasswordInput.text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
        {
            Debug.LogWarning("[RetroAuth] Please fill in both username and password.");
            return;
        }

        Debug.Log($"[RetroAuth] Logging in as: {user}");
    }

    private void OnSignupClicked()
    {
        string user = signupUsernameInput.text.Trim();
        string email = signupEmailInput.text.Trim();
        string pass = signupPasswordInput.text;
        string confirm = signupConfirmPasswordInput.text;

        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            Debug.LogWarning("[RetroAuth] All fields are required.");
            return;
        }

        if (pass != confirm)
        {
            Debug.LogWarning("[RetroAuth] Passwords do not match.");
            return;
        }

        Debug.Log($"[RetroAuth] Registered new user: {user} ({email})");
    }
}
