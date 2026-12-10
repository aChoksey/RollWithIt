using UnityEngine;

public class UI : MonoBehaviour
{
    public CanvasGroup StartScreenCanvasGroup;
    public CanvasGroup LevelSelectScreenCanvasGroup;
    
    public void HideStartScreen() 
    {
        CanvasGroupDisplayer.Hide(StartScreenCanvasGroup);
    }
    public void ShowStartScreen() 
    {
        CanvasGroupDisplayer.Show(StartScreenCanvasGroup);
    }
    public void HideLevelSelectScreen() 
    {
        CanvasGroupDisplayer.Hide(LevelSelectScreenCanvasGroup);
    }
    public void ShowLevelSelectScreen() 
    {
        CanvasGroupDisplayer.Show(LevelSelectScreenCanvasGroup);
    }
}
