using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = true;

    [SerializeField] private InputActionProperty pauseButton;

    public bool IsPaused
    {
        get { return isPaused; }
    }

    private void Update()
    {
        // Read pause
        if (pauseButton.action.WasPressedThisFrame())
        {
            TogglePause(true);
        }
    }

    [SerializeField] private GameObject pauseMenu;

    public void TogglePause(bool showPauseMenu)
    {
        isPaused = !isPaused;
        // Show/hide pause menu

        pauseMenu.SetActive(isPaused && showPauseMenu);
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
