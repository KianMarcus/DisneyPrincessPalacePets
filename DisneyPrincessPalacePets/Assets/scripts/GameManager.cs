using UnityEngine;
using UnityEngine.UI;



public class GameManager : MonoBehaviour
{
    public int level = 1;
    public int taskDone = 0;
    public int taskPerLevel = 3;



    public Slider levelBar;
    public static GameManager instance;

    void Awake()
    {
        instance = this; // remember which object is the GameManager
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
            Debug.Log("Level up! Level ");
        }

        UpdateLevelBar();
    }

    void UpdateLevelBar()
    {
        levelBar.maxValue = taskPerLevel;
        levelBar.value = taskDone;

    }
}
