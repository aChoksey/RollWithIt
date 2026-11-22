using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    public UI UI;

    public void Start()
    {
        UI.HideLevelSelectScreen();
    }
    public void Update()
    {
        
    }

    public void OnStartButtonClicked()
    {
        SwitchToLevelSelectScreen();
    }

    private void StartPLacers()
    {
        
    }

    public void StopPlacers()
    {
        
    }
    

    public void SwitchToLevelSelectScreen()
    {
        UI.HideStartScreen();
        UI.ShowLevelSelectScreen();
    }

    public void InitializeGame()
    {
        UI.HideStartScreen();
        UI.HideLevelSelectScreen();
        //StartPLacers();
    }

    public void OnResetButtonClicked()
    {
        //Reset level
    }
    
    public void OnQuitButtonClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
