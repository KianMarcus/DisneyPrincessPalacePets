using UnityEngine;

// The ChangeTo functions decide WHEN to switch, and SetState decides WHAT happens
public class PetState : MonoBehaviour
{
    // The other scripts on the pet, one for each job
    PetMovement petMovement;
    PetHunger petHunger;
    PetClean petClean;

    PetPlay petPlay;

    // Pet stats: each one drops over time, and a task starts when it reaches 20
    // The starting values are different so the order is Hungry, Dirty, then Bored
    // The drop speeds are the same so that order keeps repeating

    public float hunger = 60f;
    public float hungerdrop = 2f;
    
    public float cleanliness = 80f;
    public float cleandrop = 2f;

    public float boredom = 100f;
    public float boredrop = 2f;
    
    // Used to switch between Idle and Walking
    public float stateTimer = 0f;
    public float idleTime = 1f;
    public float walkTime = 3f;




    public void Start()
    {
        petMovement = GetComponent<PetMovement>();
        petHunger = GetComponent<PetHunger>();
        petClean = GetComponent<PetClean>();
        petPlay = GetComponent<PetPlay>();

        SetState(State.Idle);
    }

    public void Update()
    {
        // Stats only drop when the pet is Idle or Walking, so they pause during a task

        if (state == State.Idle || state == State.Walking)
        {
            hunger -= hungerdrop * Time.deltaTime;
        }

        if (state == State.Idle || state == State.Walking)
        {
            cleanliness -= cleandrop * Time.deltaTime;
        }

        if (state == State.Idle || state == State.Walking)
        {
            boredom -= boredrop * Time.deltaTime;
        }

        // Count how long the pet has been in this state
        stateTimer += Time.deltaTime;

        // Check every frame if the pet should change state
        ChangetoHungry();
        ChangetoIdle();
        ChangetoDirty();
        ChangetoBored();
        ChangeToWalking();

    }

    // The state the pet is in now
    public State state;
    // Used so the pet can only be in one of these states at a time
    public enum State
    {
        Idle,
        Walking,
        Hungry,
        Bored,
        Dirty,

    }

     // Changes the state and runs what should happen in it
    public void SetState(State newState)
    {
        state = newState;
        stateTimer = 0f;    // restart the timer for the new state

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
                petPlay.enabled = true;
                break;
            case State.Dirty:
                petMovement.enabled = false;
                petClean.enabled = true;
                petClean.MakeDirty();
                break;
        }

        Debug.Log($"Pet state changed to: {newState}");

    }

    // Pet gets hungry when hunger reaches 20
    public void ChangetoHungry()
    {
        if (state != State.Hungry && hunger <= 20f)
        {
            SetState(State.Hungry);
        }
    }

    // Goes back to Idle when a task is finished or the walk is over
    public void ChangetoIdle()
    {
        if (state == State.Hungry && petHunger.isFull == true)
        {
            hunger = 100f;
            GameManager.instance.TaskComplete();
            SetState(State.Idle);
        }
        if (state == State.Dirty && petClean.isClean == true)
        {
            cleanliness = 100f;
            GameManager.instance.TaskComplete();
            SetState(State.Idle);
        }

        if (state == State.Bored && petPlay.isEntertained == true)
        {
            boredom = 100f;
            petPlay.isEntertained = false;
            petPlay.enabled = false;
            GameManager.instance.TaskComplete();
            SetState(State.Idle);
        }

        if (state == State.Walking && stateTimer >= walkTime)
        {
            SetState(State.Idle);
        }
    }

    // Pet gets dirty when cleanliness reaches 20
    public void ChangetoDirty()
    {
        if (state != State.Dirty && cleanliness <= 20f)
        {
            SetState(State.Dirty);
        }
    }

    // Pet gets bored when boredom reaches 20
    public void ChangetoBored()
    {
        if (state != State.Bored && boredom <= 20f)
        {
            SetState(State.Bored);
        }
    }

    // Pet starts walking after standing still for long enough
    public void ChangeToWalking()
    {
        if (state == State.Idle && stateTimer >= idleTime)
        {
            SetState(State.Walking);
        }
    }
}


