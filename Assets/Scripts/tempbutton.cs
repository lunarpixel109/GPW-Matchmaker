using UnityEngine;

public class tempbutton : MonoBehaviour
{
    public TutorialManager TutorialManager;

    public void endTutorial()
    {
        TutorialManager.endCurrentTutorial();
    }
}
