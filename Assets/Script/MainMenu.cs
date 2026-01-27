using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene(1);
        General.lives = 5;
    }

    public void Quit()
    {
        Application.Quit();
    }
}
