using UnityEngine;

public class PetState : MonoBehaviour
{

    public void Start()
    {
        SetState(State.Idle);
    }
    public State state;
    public enum State
    {
        Idle,
        Walking,
        Hungry,
        Bored,
        Sleeping,

    }

    public void SetState(State newState)
    {
        state = newState;

        switch (newState)
        {
            case State.Idle:
                // Implement logic for Idle state
                break;
            case State.Walking:
                // Implement logic for Walking state
                break;
            case State.Hungry:
                // Implement logic for Hungry state
                break;
            case State.Bored:
                // Implement logic for Bored state
                break;
            case State.Sleeping:
                // Implement logic for Sleeping state
                break;
        }

        // Implement state change logic here
        Debug.Log($"Pet state changed to: {newState}");

    }

    public void ChangetoIdle()
    {
        Debug.Log("Changing to Idle state");
    }

    public void ChangeToWalking()
    {
        Debug.Log("Changing to walking state");
    }
    
    public void ChangeToHungry()
    {
        Debug.Log("Changing to hungry state");
    }

    public void ChangeToBored()
    {
        Debug.Log("Changing to bored state");
    }

}
