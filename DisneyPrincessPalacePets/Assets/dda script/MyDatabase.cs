using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Auth;

public class DatabaseManager : MonoBehaviour
{  
    [SerializeField] float timerTimer = 5f;
    float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= timerTimer)
        {
            SaveToDatabase("PlayerName", "CharacterType", new Vector3(0, 0, 0), 1);
            timer = 0f;
        }
    }

    public void SaveToDatabase(string name, string character, Vector3 position , int level)
    {   
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null)
        {
            Debug.LogError("User is not authenticated. Cannot save data.");

            return;
        }

        // Convert data to JSON format
        Player playerData = new Player(name, character, position , level);
        string playerDataJSON = JsonUtility.ToJson(playerData);

        // Save data to Firebase Realtime Database under the user's UID
        FirebaseDatabase.DefaultInstance.GetReference("players").Child(user.UserId).SetRawJsonValueAsync(playerDataJSON).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Failed to save data: " + task.Exception);
                return;
            }

            Debug.Log("Data saved successfully for user: " + user.UserId);
        });
    }   
}