using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = true;

    [SerializeField] private InputActionProperty pauseButton;

    [SerializeField] private GameObject leftPokeInteractor;
    [SerializeField] private GameObject rightPokeInteractor;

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

        leftPokeInteractor.SetActive(isPaused);
        rightPokeInteractor.SetActive(isPaused);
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
