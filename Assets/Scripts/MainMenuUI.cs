using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("CharacterCreator");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Spēle aizvērta");
    }
}