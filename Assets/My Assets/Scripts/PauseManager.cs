using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = true;

    [SerializeField] private InputActionProperty[] pauseButtons;

    public bool IsPaused
    {
        get { return isPaused; }
    }

    private void Update()
    {
        // Read pause
        foreach (var button in pauseButtons)
        {
            if (button.action.WasPressedThisFrame())
            {
                TogglePause();
            }
        }
    }

    [SerializeField] private GameObject pauseMenu;

    public void TogglePause()
    {
        isPaused = !isPaused;
        // Show/hide pause menu

        pauseMenu.SetActive(isPaused);
    }

    public void Restart()
    {
        SceneManager.LoadScene(0);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
