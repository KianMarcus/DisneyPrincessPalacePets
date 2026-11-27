using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum PetState
{
    Idle,
    Walk,
    Pet,
    Play,
    Feed
}

public class BarUI : MonoBehaviour
{
    public PetState petState;

    void StateMachine()
    {
        switch (petState)
        {
            case PetState.Pet:
                break;
            case PetState.Idle:
                break;
            case PetState.Play:
                break;
            default:
                break;
        }
    }

    private float happiness = 0;
    private float cleanliness = 0;
    private float fullness = 0;
    private float max = 100;

    public Image bar;
    public float duration = 30f;

    private float remainingTime;

    void Update()
    {
        StateMachine();

    }

    /// <summary>
    /// Update the pet's state to feed, and increase fullness
    /// </summary>
    public void FeedThePet()
    {
        fullness += 15;
        if (fullness > max)
        {
            fullness = max;
        }
        Debug.Log("Fullness: " + fullness);

        petState = PetState.Feed;
    }

    public void CleanThePet()
    {
        cleanliness += 20;
        if (cleanliness > max)
        {
            cleanliness = max;
        }
        Debug.Log("Cleanliness: " + cleanliness);
    }

    public void PlayWithPet()
    {
        happiness += 10;
        if (happiness > max)
        {
            happiness = max;
        }
        Debug.Log("Happiness: " + happiness);
    }

    // TODO: Implement stat values for fullness, cleanliness, and happiness
    // TODO: Link stat to statemachine to change pet state based on stat values

}


