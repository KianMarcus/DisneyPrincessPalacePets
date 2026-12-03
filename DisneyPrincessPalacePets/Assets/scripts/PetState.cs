using UnityEngine;

public class PetState : MonoBehaviour
{
    PetMovement petMovement;
    PetHunger petHunger;

    public float hunger = 100f;
    public float hungerdrop = 5f;
    public void Start()
    {
        petMovement = GetComponent<PetMovement>();
        petHunger = GetComponent<PetHunger>();

        SetState(State.Idle);
    }

    public void Update()
    {
        if (state == State.Idle || state == State.Walking)
        {
            hunger -= hungerdrop * Time.deltaTime;
        }

        ChangetoHungry();
        ChangetoIdle();

    }

    public State state;
    public enum State
    {
        Idle,
        Walking,
        Hungry,
        Bored,
        Dirty,

    }

    public void SetState(State newState)
    {
        state = newState;

        switch (newState)
        {
            case State.Idle:
                petMovement.enabled = false;
                break;
            case State.Walking:
                petMovement.enabled = true;
                break;
            case State.Hungry:
                petMovement.enabled = false;
                petHunger.Order();
                break;
            case State.Bored:
                petMovement.enabled = false;
                break;
            case State.Dirty:
                petMovement.enabled = false;
                break;
        }

        // Implement state change logic here
        Debug.Log($"Pet state changed to: {newState}");

    }

    public void ChangetoHungry()
    {
        if (state != State.Hungry && hunger <= 20f)
        {
            SetState(State.Hungry);
        }
    }

    public void ChangetoIdle()
    {
        if (state == State.Hungry && petHunger.isFull == true)
        {
            hunger = 100f;
            SetState(State.Idle);
        }
    }


}
