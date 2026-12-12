using UnityEngine;
using UnityEngine.UI;

// Holds the pet's progress so it can be saved to and loaded from Firebase

// Not MonoBehaviour, because only stores data
public class PetData
{
    public int petLevel;
    public int hungerCount;
    public int cleanCount;
    public int playCount;

    // Fills in petData values
    public PetData(int level, int hunger, int clean, int play)
    {
        petLevel = level;
        hungerCount = hunger;
        cleanCount = clean;
        playCount = play;
    }
}

public class GameManager : MonoBehaviour
{   
    //Level up sound
    [SerializeField] AudioSource leveling;

    //Level progress
    public int level = 1;
    public int taskDone = 0;
    public int taskPerLevel = 3;

    //Counts task competion
    public int hungerCount = 0;
    public int cleanCount = 0;
    public int playCount = 0;

    //Win panel
    public GameObject winScreen;


    public Slider levelBar;
    public static GameManager instance;

    //When scene closes
    void OnDisable()
    {
        Debug.Log("GameManager disabled. Current level: " + level);
    }

    void Awake()
    {
        instance = this; // remember which object is the GameManager

        LoadPetData(AuthManager.petData);
        Debug.Log("GameManager started. Current level: " + level);
    }
    
    void Start()
    {
        UpdateLevelBar();
    }

    //Each time a task is done

    public void TaskComplete()
    {
        taskDone += 1;

        if (taskDone >= taskPerLevel)
        {
            level += 1;
            taskDone = 0;
            leveling.Play();
            Debug.Log("Level up! Level ");
        
            //check for win screen requirements
            if (level ==2)
            {
                winScreen.SetActive(true);
            }
        }
        UpdateLevelBar();
    }

    //Matches bar to task
    void UpdateLevelBar()
    {
        levelBar.maxValue = taskPerLevel;
        levelBar.value = taskDone;
    }

    // Copies saved progress into the game
    void LoadPetData(PetData petData)
    {
        if (petData == null)
        {
            return;
        }
        // Use the saved level if it is above 0, otherwise start at level 1
        level = petData.petLevel > 0 ? petData.petLevel : 1;
        hungerCount = petData.hungerCount;
        cleanCount = petData.cleanCount;
        playCount = petData.playCount;
        UpdateLevelBar();
    }
}
