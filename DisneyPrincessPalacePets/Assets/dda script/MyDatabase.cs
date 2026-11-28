using UnityEngine;
using Firebase.Database;
using Firebase.Extensions;
using System.Collections.Generic;

public class MyDatabase : MonoBehaviour
{ 
public string character;
    void Start()
    {
        //Create a new player object//
        //name= GameObject's name
        //character = Script's character
        // var player = new Player(name, character, transform.position );

        // //Convert player object to JSON string
        // var json = JsonUtility.ToJson(player);

        // //Print it out on the Console
        // Debug.Log(json);

        //Save the player to the database
        // FirebaseDatabase
        //     .DefaultInstance
        //     .RootReference
        //     .Child(name)
        //     .SetRawJsonValueAsync(json);

        // FirebaseDatabase
        //     .DefaultInstance
        //     .RootReference
        //     .Child(name)//Use the GameObject name as the Child Key
        //     .GetValueAsync()
        //     .ContinueWithOnMainThread(task =>
        //     {   
        //         //Get a snapshot of the data retrieved//
        //         var snapshot = task.Result;
        //         //Get the JSON string from the data//
        //         var json = snapshot.GetRawJsonValue();
        //         // Print it out//
        //         Debug.Log(json);
        //     });

            // FirebaseDatabase
            //     .DefaultInstance
            //     .GetReference("Gladis")
            //     .Child("position")
            //     .ValueChanged += PositionChanged;

            var d = new Dictionary<string, int>();
            d["Level1"] = 10;
            d["Level2"] = 20;

            // FirebaseDatabase
            //     .DefaultInstance
            //     .GetReference("Gladis")
            //     .Child("score")
            //     .SetValueAsync(d);

    }

    // void PositionChanged(object sender, ValueChangedEventArgs args)
    // {
    //     //Get a snapshot of the data retrieved//
    //     var snapshot = args.Snapshot;
    //     //Get the JSON of the changed value//
    //     var json = snapshot.GetRawJsonValue();
    //     //Convert the JSON string to a Vector3//
    //     var pos = JsonUtility.FromJson<Vector3>(json);
    //     //Move the current object to the new position//
    //     transform.position = pos;
    //     Debug.Log($"New position: {pos}");
    // }

    //Dictionary is a key-value pair//

    void Update()
    {   
        var player = new Player("Bob", "Builder", transform.position);
        var json = JsonUtility.ToJson(player);
        Debug.Log(json);
        FirebaseDatabase
            .DefaultInstance
            .GetReference("Bob")
            .SetRawJsonValueAsync(json);
        
    }
}