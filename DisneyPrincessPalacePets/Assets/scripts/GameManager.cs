using UnityEngine;
using UnityEngine.UI;

public class PetData
{
    public int petLevel;
    public int hungerCount;
    public int cleanCount;
    public int playCount;


    /// <summary>
    /// Initializes a new instance of the PetData class with the specified level.
    /// </summary>
    /// <param name="level">The level of the pet.</param>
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
    [SerializeField] AudioSource leveling;
    public int level = 1;
    public int taskDone = 0;
    public int taskPerLevel = 3;

    public int hungerCount = 0;
    public int cleanCount = 0;
    public int playCount = 0;

    public GameObject winScreen;


    public Slider levelBar;
    public static GameManager instance;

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

    public void TaskComplete()
    {
        taskDone += 1;

        if (taskDone >= taskPerLevel)
        {
            level += 1;
            taskDone = 0;
            leveling.Play();
            Debug.Log("Level up! Level ");
        
            if (level ==2)
            {
                winScreen.SetActive(true);
            }
        }
        UpdateLevelBar();
    }

    void UpdateLevelBar()
    {
        levelBar.maxValue = taskPerLevel;
        levelBar.value = taskDone;
    }

    void LoadPetData(PetData petData)
    {
        if (petData == null)
        {
            return;
        }

        level = petData.petLevel > 0 ? petData.petLevel : 1;
        hungerCount = petData.hungerCount;
        cleanCount = petData.cleanCount;
        playCount = petData.playCount;
        UpdateLevelBar();
    }
}
