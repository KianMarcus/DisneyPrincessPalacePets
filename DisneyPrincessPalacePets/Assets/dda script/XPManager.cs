using System;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Extensions;

public class XPManager : MonoBehaviour
{
    private DatabaseReference dbRef;
    private bool isInitialized = false;

    public int currentXP = 0;
    public int currentLevel = 1;

    // Replace with FirebaseAuth.DefaultInstance.CurrentUser.UserId once login is added
    private string userId = "player_01";

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task => {
            if (task.Result == DependencyStatus.Available)
            {
                dbRef = FirebaseDatabase.DefaultInstance.RootReference;
                isInitialized = true;
                LoadPlayerXP();
            }
            else
            {
                Debug.LogError("Could not resolve Firebase dependencies: " + task.Result);
            }
        });
    }

    // 1. Load XP & Level safely
    public void LoadPlayerXP()
    {
        if (!isInitialized) return;

        dbRef.Child("users").Child(userId).GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Failed to load XP: " + task.Exception);
                return;
            }

            DataSnapshot snapshot = task.Result;
            if (snapshot.Exists)
            {
                // Safe parsing in case one field is missing in the JSON tree
                if (snapshot.Child("xp").Exists)
                    currentXP = Convert.ToInt32(snapshot.Child("xp").Value);

                if (snapshot.Child("level").Exists)
                    currentLevel = Convert.ToInt32(snapshot.Child("level").Value);

                Debug.Log($"Loaded -> Level: {currentLevel} | XP: {currentXP}");
            }
            else
            {
                // First-time player: initialize default values
                SaveXPToDatabase(0, 1);
            }
        });
    }

    // 2. Award XP using an atomic Transaction (prevents rapid clicks from overwriting each other)
    public void AddXP(int amountEarned)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("Firebase is not ready yet!");
            return;
        }

        DatabaseReference userRef = dbRef.Child("users").Child(userId);
        int previousLevel = currentLevel;

        userRef.RunTransaction(mutableData =>
        {
            Dictionary<string, object> userData = mutableData.Value as Dictionary<string, object>;
            if (userData == null)
            {
                userData = new Dictionary<string, object>();
            }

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
                Debug.LogError("XP Transaction failed: " + task.Exception);
                return;
            }

            DataSnapshot snapshot = task.Result;
            if (snapshot.Exists)
            {
                currentXP = Convert.ToInt32(snapshot.Child("xp").Value);
                currentLevel = Convert.ToInt32(snapshot.Child("level").Value);

                if (currentLevel > previousLevel)
                {
                    Debug.Log("LEVEL UP! Reached Level " + currentLevel);
                }
                Debug.Log($"Saved -> Level: {currentLevel}, XP: {currentXP}");
            }
        });
    }

    private void SaveXPToDatabase(int xp, int level)
    {
        Dictionary<string, object> userData = new Dictionary<string, object>
        {
            { "xp", xp },
            { "level", level }
        };

        dbRef.Child("users").Child(userId).UpdateChildrenAsync(userData).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
                Debug.LogError("Save failed: " + task.Exception);
        });
    }
}

