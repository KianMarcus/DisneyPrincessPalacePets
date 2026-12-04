using System;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;

public class XPManager : MonoBehaviour
{
    public static XPManager Instance;

    private DatabaseReference dbRef;
    private FirebaseAuth auth;
    private bool isInitialized;
    private string loadedUserId;
    private string loadingUserId;

    public int currentXP = 0;
    public int currentLevel = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        Instance = this;
    }

    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        auth.StateChanged += AuthStateChangedHandler;
        

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Could not check Firebase dependencies: " + task.Exception);
                return;
            }

            if (task.Result != DependencyStatus.Available)
            {
                Debug.LogError("Could not resolve Firebase dependencies: " + task.Result);
                return;
            }

            dbRef = FirebaseDatabase.DefaultInstance.RootReference;
            isInitialized = true;
            Debug.Log("Firebase initialized for XP manager.");
            LoadPlayerXP();
        });
    }

    private void OnDestroy()
    {
        if (auth != null)
            auth.StateChanged -= AuthStateChangedHandler;
    }

    private void AuthStateChangedHandler(object sender, EventArgs e)
    {
        var user = auth.CurrentUser;
        if (user == null)
        {
            loadedUserId = null;
            loadingUserId = null;
            currentXP = 0;
            currentLevel = 1;
            return;
        }

        Debug.Log("XP manager detected signed-in user: " + user.UserId);
        if (isInitialized && loadedUserId != user.UserId && loadingUserId != user.UserId)
            LoadPlayerXP();
    }

    public void LoadPlayerXP()
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Cannot load XP: Firebase is not ready yet.");
            return;
        }

        var user = auth.CurrentUser;
        if (user == null)
        {
            Debug.LogWarning("Cannot load XP: no user is signed in.");
            return;
        }

        string userId = user.UserId;
        if (loadedUserId == userId || loadingUserId == userId)
            return;

        loadingUserId = userId;
        dbRef.Child("users").Child(userId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                loadingUserId = null;
                Debug.LogError("Failed to load XP: " + task.Exception);
                return;
            }

            if (auth.CurrentUser == null || auth.CurrentUser.UserId != userId)
            {
                loadingUserId = null;
                return;
            }

            DataSnapshot snapshot = task.Result;
            if (snapshot.Exists)
            {
                if (snapshot.Child("xp").Exists)
                    currentXP = Convert.ToInt32(snapshot.Child("xp").Value);

                if (snapshot.Child("level").Exists)
                    currentLevel = Convert.ToInt32(snapshot.Child("level").Value);
            }
            else
            {
                currentXP = 0;
                currentLevel = 1;
                SaveXPToDatabase(userId, currentXP, currentLevel);
            }

            loadedUserId = userId;
            loadingUserId = null;
            Debug.Log($"Loaded -> Level: {currentLevel} | XP: {currentXP}");
        });
    }

    public void SavePlayerXP()
    {
        var user = auth != null ? auth.CurrentUser : null;
        if (!isInitialized || user == null)
        {
            Debug.LogError("Cannot save XP: Firebase is not ready or no user is signed in.");
            return;
        }

        if (loadedUserId != user.UserId)
        {
            Debug.LogWarning("Cannot save XP: player progress has not finished loading.");
            return;
        }

        SaveXPToDatabase(user.UserId, currentXP, currentLevel);
    }

    public void AddXP(int amountEarned)
    {
        var user = auth != null ? auth.CurrentUser : null;
        if (!isInitialized || user == null)
        {
            Debug.LogWarning("Cannot add XP: Firebase is not ready or no user is signed in.");
            return;
        }

        if (loadedUserId != user.UserId)
        {
            Debug.LogWarning("Cannot add XP: player progress has not finished loading.");
            return;
        }

        string userId = user.UserId;
        DatabaseReference userRef = dbRef.Child("users").Child(userId);
        int previousLevel = currentLevel;

        userRef.RunTransaction(mutableData =>
        {
            Dictionary<string, object> userData = mutableData.Value as Dictionary<string, object>;
            if (userData == null)
                userData = new Dictionary<string, object>();

            int dbXP = userData.ContainsKey("xp") ? Convert.ToInt32(userData["xp"]) : 0;
            int updatedXP = dbXP + amountEarned;
            int updatedLevel = Mathf.FloorToInt(updatedXP / 100f) + 1;

            userData["xp"] = updatedXP;
            userData["level"] = updatedLevel;
            mutableData.Value = userData;
            return TransactionResult.Success(mutableData);
        }).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("XP transaction failed: " + task.Exception);
                return;
            }

            if (auth.CurrentUser == null || auth.CurrentUser.UserId != userId)
                return;

            DataSnapshot snapshot = task.Result;
            if (!snapshot.Exists)
                return;

            currentXP = Convert.ToInt32(snapshot.Child("xp").Value);
            currentLevel = Convert.ToInt32(snapshot.Child("level").Value);

            if (currentLevel > previousLevel)
                Debug.Log("LEVEL UP! Reached Level " + currentLevel);

            Debug.Log($"Saved -> Level: {currentLevel}, XP: {currentXP}");
        });
    }

    private void SaveXPToDatabase(string userId, int xp, int level)
    {
        Dictionary<string, object> userData = new Dictionary<string, object>
        {
            { "xp", xp },
            { "level", level }
        };

        dbRef.Child("users").Child(userId).UpdateChildrenAsync(userData).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Save failed: " + task.Exception);
                return;
            }

            Debug.Log($"Progress saved -> Level: {level} | XP: {xp}");
        });
    }
}
