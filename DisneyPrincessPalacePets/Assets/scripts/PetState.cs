using UnityEngine;

public class PetState : MonoBehaviour
{
    PetMovement petMovement;
    PetHunger petHunger;
    PetClean petClean;

    PetPlay petPlay;

    public float hunger = 60f;
    public float hungerdrop = 2f;
    
    public float cleanliness = 80f;
    public float cleandrop = 2f;

    public float boredom = 100f;
    public float boredrop = 2f;
    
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

        stateTimer += Time.deltaTime;

        ChangetoHungry();
        ChangetoIdle();
        ChangetoDirty();
        ChangetoBored();
        ChangeToWalking();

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
        stateTimer = 0f;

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

    public void ChangetoDirty()
    {
        if (state != State.Dirty && cleanliness <= 20f)
        {
            SetState(State.Dirty);
        }
    }

    public void ChangetoBored()
    {
        if (state != State.Bored && boredom <= 20f)
        {
            SetState(State.Bored);
        }
    }

    public void ChangeToWalking()
    {
        if (state == State.Idle && stateTimer >= idleTime)
        {
            SetState(State.Walking);
        }
    }
}


