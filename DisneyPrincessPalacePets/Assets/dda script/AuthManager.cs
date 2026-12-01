using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using Firebase.Auth;
using System;
using UnityEngine.SceneManagement;
using Firebase;



public class AuthManager : MonoBehaviour
{

    public TMP_Text errorMessage;

    public TMP_InputField email;

    public TMP_InputField password;

    public GameObject errorPanel;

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



    private bool CheckInputs()
    {


        if (email.text.Length == 0)
        {
            errorMessage.text = "Email is empty";
            return false;
        }
        else if (password.text.Length == 0)
        {
            errorMessage.text = "Password is empty";
            return false;
        }
        else if (password.text.Length < 6)
        {
            errorMessage.text = "Password must be at least 6 characters";
            return false;
        }
        return true;
        
    }

    public void Signup()
        {
            //if (CheckInputs() == false) return;
            

            FirebaseAuth
                .DefaultInstance
                .CreateUserWithEmailAndPasswordAsync(email.text, password.text)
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

                        //create new player profile
                        var player = new Player(email.text, "Noob", transform.position);

                        //convert the player object to JSON
                        var json = JsonUtility.ToJson(player);

                        FirebaseDatabase.DefaultInstance
                            .GetReference("players")
                            .Child(user.UserId)
                            .SetRawJsonValueAsync(json);

                    }
                });
        }

    public void Login()
    {
        //if (CheckInputs() == false) return;

        FirebaseAuth.DefaultInstance
            .SignInWithEmailAndPasswordAsync(email.text, password.text)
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
                if (task.IsCanceled)
                {
                    errorMessage.text = "Login canceled";
                }
                else
                {
                    //get the user
                    var user = task.Result.User;
                    errorMessage.text = "Login successful";

                    //load the player profile from the database
                    FirebaseDatabase.DefaultInstance
                        .GetReference("players")
                        .Child(user.UserId)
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
                            }
                        });
                }
            });

    }

    public void ForgetPassword()
    {
        if (email.text.Length == 0)
        {
            errorMessage.text = "Email is empty";
            return;
        }
        FirebaseAuth.DefaultInstance
            .SendPasswordResetEmailAsync(email.text)
            .ContinueWithOnMainThread(task =>
            {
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
                }
            });            

    }

    public void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
    }
}

