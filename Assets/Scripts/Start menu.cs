using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Startmenu : MonoBehaviour
{
    [SerializeField] Scene level1;
    [SerializeField] Scene levelTutorial;

    
    
    public void StartButton()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
