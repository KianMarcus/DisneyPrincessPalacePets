using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using TMPro;
using Firebase.Auth;
using System;
using Firebase;
using UnityEngine.SceneManagement;
using System.Collections.Generic;


// Handles signup, login, logout, forget password, and saving/loading the pet's progress with Firebase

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
    // The progress loaded from Firebase. Static so it stays when the scene changes
    // GameManager can read it in the game scene
    public static PetData petData;
    private static bool isLoadingProfile = false;

    // the player logs in or out
    public void Start()
    {
        FirebaseAuth.DefaultInstance.StateChanged += AuthStateChangedHandler;
        AuthStateChangedHandler(this, EventArgs.Empty); // handles a session saved from a previous run
    }

     // Stops old handlers piling up each time you come back to the login scene
    private void OnDestroy()
    {
        // stops old handlers piling up each time you come back to the login scene
        FirebaseAuth.DefaultInstance.StateChanged -= AuthStateChangedHandler;
    }

    // Runs when the player logs in or out
    private void AuthStateChangedHandler(object sender, EventArgs e)
    {
        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            petData = null;
            Debug.Log("not logged in");
            return;
        }

        if (isLoadingProfile) return; // the event can fire more than once
        isLoadingProfile = true;

        Debug.Log("User logged in");
        LoadProfileThenEnterGame(user.UserId);
    }

    // Loads the player's progress from Firebase, then opens the game scene
    private void LoadProfileThenEnterGame(string userId)
    {
        FirebaseDatabase.DefaultInstance
            .GetReference("users")
            .Child(userId)                 // the whole user, not just "level"
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    isLoadingProfile = false;
                    Debug.LogError("Failed to load profile: " + task.Exception);
                    if (errorMessage != null) errorMessage.text = "Could not load your pet";
                    return;
                }

                DataSnapshot snapshot = task.Result;

                // brand new account: nothing saved yet, so create it first
                if (snapshot.Exists == false)
                {
                    CreateProfileThenEnterGame(userId);
                    return;
                }

                isLoadingProfile = false;
                petData = new PetData(
                    ReadCount(snapshot, "level"),
                    ReadCount(snapshot, "hungerCount"),
                    ReadCount(snapshot, "cleanCount"),
                    ReadCount(snapshot, "playCount"));

                Debug.Log("Player profile loaded for user: " + userId + " level " + petData.petLevel
                    + " hunger " + petData.hungerCount + " clean " + petData.cleanCount + " play " + petData.playCount);

                // only now is petData ready for GameManager.Awake()
                SceneManager.LoadScene("ARscene");
            });
    }

    // Saves the starting values for a new account, then enters the game once the write is done
    private void CreateProfileThenEnterGame(string userId)
    {
        Dictionary<string, object> newProfile = new Dictionary<string, object>();
        newProfile["level"] = 1;
        newProfile["hungerCount"] = 0;
        newProfile["cleanCount"] = 0;
        newProfile["playCount"] = 0;

        FirebaseDatabase.DefaultInstance
            .GetReference("users")
            .Child(userId)
            .UpdateChildrenAsync(newProfile)
            .ContinueWithOnMainThread(task =>
            {
                isLoadingProfile = false;

                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.LogError("Failed to create player profile: " + task.Exception);
                    if (errorMessage != null) errorMessage.text = "Could not create your pet";
                    return;
                }

                Debug.Log("Player profile created for user: " + userId);
                petData = new PetData(1, 0, 0, 0);

                // the profile is saved, so it's safe to leave the login scene now
                SceneManager.LoadScene("ARscene");
            });
    }

    // Reads a saved number; if it's missing (new account), start at 0
    private static int ReadCount(DataSnapshot snapshot, string key)
    {
        if (snapshot == null || !snapshot.HasChild(key))
            return 0;

        return Convert.ToInt32(snapshot.Child(key).Value); // the value comes back as a long
    }




    //Welcome panel
    public void ShowWelcome()
    {
        panelManager.ShowWelcome();
    }

    // Makes a new account with the email and password typed in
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
                        //create new player profile: level is stored as a plain int
                        FirebaseDatabase.DefaultInstance
                            .GetReference("users")
                            .Child(user.UserId)
                            .Child("level")
                            .SetValueAsync(1)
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

    //Logs in with the email and password typed in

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
                    // the profile is loaded by AuthStateChangedHandler, which signing in triggers
                }
            });

    }

    //emails a reset link to the email in the login box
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

    // Saves the progress to Firebase
    public static void SavePlayer()
    {
        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null || GameManager.instance == null)
        {
            Debug.LogError("Cannot save: no user signed in or no GameManager.");
            return;
        }

        GameManager gm = GameManager.instance;
        petData = new PetData(gm.level, gm.hungerCount, gm.cleanCount, gm.playCount);

        // all four values in one write
        // (out of syllabus: UpdateChildrenAsync only changes these keys and leaves anything else under the user alone)
        Dictionary<string, object> saveData = new Dictionary<string, object>();
        saveData["level"] = gm.level;
        saveData["hungerCount"] = gm.hungerCount;
        saveData["cleanCount"] = gm.cleanCount;
        saveData["playCount"] = gm.playCount;

        FirebaseDatabase.DefaultInstance
            .GetReference("users")
            .Child(user.UserId)
            .UpdateChildrenAsync(saveData).ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.LogError("Failed to save player data: " + task.Exception);
                    return;
                }

                Debug.Log("Player data saved for user: " + user.UserId + " level " + gm.level
                    + " hunger " + gm.hungerCount + " clean " + gm.cleanCount + " play " + gm.playCount);
            });
    }

    // Deletes the player's saved progress (the account itself stays)
    public static void DeletePlayer()
    {
        Debug.Log("Delete clicked");

        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            Debug.LogError("Cannot delete player: no user is signed in.");
            return;
        }

        FirebaseDatabase.DefaultInstance
            .GetReference("users")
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
    public static void SignOut()
    {
        FirebaseAuth.DefaultInstance.SignOut();
        Debug.Log("User signed out.");
    }
}

