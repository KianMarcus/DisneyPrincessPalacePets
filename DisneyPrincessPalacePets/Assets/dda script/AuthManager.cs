using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using Firebase.Auth;
using System;
using Firebase;



public class AuthManager : MonoBehaviour
{

    public TMP_Text errorMessage;
    public TMP_InputField emailSignup;
    public TMP_InputField usernameSignup;
    public TMP_InputField passwordSignup;
    public TMP_InputField emailLogin;
    public TMP_InputField passwordLogin;
    public GameObject errorPanel;
    public PanelManager panelManager;

public void Start()
{
    FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangedHandler;

}

private void AuthStateChangedHandler(object sender, EventArgs e)
{
    if (FirebaseAuth.DefaultInstance.CurrentUser != null)
    {
        //user is logged in
        Debug.Log("User logged in");
        //SceneManager.LoadScene("MainMenu");
    }
    else
    {
        Debug.Log("not logged in");
    }
}



    public void ShowWelcome()
    {
        panelManager.ShowWelcome();
    }

    public void Signup()
        {
            //if (CheckInputs() == false) return;
            

            FirebaseAuth
                .DefaultInstance
                .CreateUserWithEmailAndPasswordAsync(emailSignup.text, passwordSignup.text)
                .ContinueWithOnMainThread(task =>
                {
                    if (task.IsFaulted)
                    {
                        Debug.Log(task.Exception);
                        errorMessage.text = task.Exception.Message;

                        var firebaseException = task.Exception.GetBaseException() as FirebaseException;
                        var authError = (AuthError)firebaseException.ErrorCode;

                        errorPanel.SetActive(true);

                        switch (authError)
                        {
                            case AuthError.MissingEmail:
                                errorMessage.text = "Missing Email";
                                Debug.Log("Missing Email");
                                break;
                            case AuthError.MissingPassword:
                                errorMessage.text = "Missing Password";
                                break;
                            case AuthError.InvalidEmail:
                                errorMessage.text = "Invalid Email";
                                break;
                            case AuthError.EmailAlreadyInUse:
                                errorMessage.text = "Email Already In Use";
                                break;
                            case AuthError.WeakPassword:
                                errorMessage.text = "Weak Password";
                                break;
                            default:
                                errorMessage.text = "Unknown Error";
                                break;

                        }
                                



                    }
                    else if (task.IsCanceled)
                    {
                        errorMessage.text = "Signup canceled";
                    }
                    else
                    {
                        //get the user
                        var user = task.Result.User;
                        errorMessage.text = "Sign up successful";
                        Debug.Log("Signup successful for user: " + user.UserId);
                        ShowWelcome();
                        //create new player profile
                        var player = new Player(emailSignup.text, usernameSignup.text, transform.position, 1);

                        //convert the player object to JSON
                        var json = JsonUtility.ToJson(player);

                        FirebaseDatabase.DefaultInstance
                            .GetReference("players")
                            .Child(user.UserId)
                            .Child("XPlevel")
                            .SetRawJsonValueAsync(json)
                            .ContinueWithOnMainThread(saveTask =>
                            {
                                if (saveTask.IsFaulted || saveTask.IsCanceled)
                                {
                                    Debug.LogError("Failed to create player profile: " + saveTask.Exception);
                                    return;
                                }

                                Debug.Log("Player profile created for user: " + user.UserId);
                            });

                    }
                });
        }

    public void Login()
    {
        //if (CheckInputs() == false) return;

        FirebaseAuth.DefaultInstance
            .SignInWithEmailAndPasswordAsync(emailLogin.text, passwordLogin.text)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.Log(task.Exception);
                    errorMessage.text = task.Exception.Message;

                    var firebaseException = task.Exception.GetBaseException() as FirebaseException;
                    var authError = (AuthError)firebaseException.ErrorCode;

                    errorPanel.SetActive(true);

                    switch (authError)
                    {
                        case AuthError.MissingEmail:
                            errorMessage.text = "Missing Email";
                            Debug.Log("Missing Email");
                            break;
                        case AuthError.MissingPassword:
                            errorMessage.text = "Missing Password";
                            break;
                        case AuthError.InvalidEmail:
                            errorMessage.text = "Invalid Email";
                            break;
                        case AuthError.EmailAlreadyInUse:
                            errorMessage.text = "Email Already In Use";
                            break;
                        case AuthError.UnverifiedEmail:
                            errorMessage.text = "Unverified Email";
                            break;
                        case AuthError.WrongPassword:
                            errorMessage.text = "Wrong Password";
                            break;
                        default:
                            errorMessage.text = "Unknown Error";
                            break;

                    }
                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Login canceled";
                }
                else
                {
                    //get the user
                    var user = task.Result.User;
                    errorMessage.text = "Login successful";
                    Debug.Log("Login successful for user: " + user.UserId);
                    ShowWelcome();

                    //load the player profile from the database
                    FirebaseDatabase.DefaultInstance
                        .GetReference("players")
                        .Child(user.UserId)
                        .Child("XPlevel")
                        .GetValueAsync()
                        .ContinueWithOnMainThread(task =>
                        {
                            if (task.IsFaulted)
                            {
                                Debug.Log(task.Exception);
                                errorMessage.text = task.Exception.Message;
                            }
                            else
                            {
                                var json = task.Result.GetRawJsonValue();
                                var player = JsonUtility.FromJson<Player>(json);
                                Debug.Log("Player profile loaded for user: " + user.UserId);
                            }
                        });
                }
            });

    }

    public void ForgetPassword()
    {
        if (emailLogin.text.Length == 0)
        {
            errorMessage.text = "Email is empty";
            errorPanel.SetActive(true);
            return;
        }
        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(emailLogin.text)
            .ContinueWithOnMainThread(task =>
            {
                errorPanel.SetActive(true);

                if (task.IsFaulted)
                {
                    Debug.Log(task.Exception);
                    errorMessage.text = task.Exception.Message;
                }
                else if (task.IsCanceled)
                {
                    errorMessage.text = "Forgot Password canceled";
                }
                else
                {

                    errorMessage.text = "Password reset email sent";
                    Debug.Log("Password reset email sent.");
                }
            });            

    }

    public void SavePlayer()
    {
        Debug.Log("Save clicked");

        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            Debug.LogError("Cannot save player: no user is signed in.");
            return;
        }

        var xpManager = FindFirstObjectByType<XPManager>();
        if (xpManager == null)
        {
            Debug.LogError("Cannot save progress: no XPManager exists in the scene.");
            return;
        }

        xpManager.SavePlayerXP();
    }

    public void DeletePlayer()
    {
        Debug.Log("Delete clicked");

        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            Debug.LogError("Cannot delete player: no user is signed in.");
            return;
        }

        FirebaseDatabase.DefaultInstance
            .GetReference("players")
            .Child(user.UserId)
            .RemoveValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.LogError("Delete failed: " + task.Exception);
                    return;
                }

                Debug.Log("Player deleted.");
            });
    }
    public void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        Debug.Log("User signed out.");
    }
}

