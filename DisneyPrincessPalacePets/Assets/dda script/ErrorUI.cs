using UnityEngine;
// Goes on the error panel: lets the player close it

// Called by the close button on the error panel
// Hides the panel this script is on

public class ErrorUI : MonoBehaviour
{
 
    public void CloseErrorPanel()
    {
        gameObject.SetActive(false);
    }
}
