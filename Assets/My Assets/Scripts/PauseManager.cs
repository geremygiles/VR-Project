using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    private bool isPaused = true;

    [SerializeField] private InputActionProperty pauseButton;

    private GameManager gameManager;

    private void OnEnable() => pauseButton.action?.Enable();
    private void OnDisable() => pauseButton.action?.Disable();

    [SerializeField] private GameObject leftPokeInteractor;
    [SerializeField] private GameObject rightPokeInteractor;

    public bool IsPaused
    {
        get { return isPaused; }
    }

    private void Start()
    {
        gameManager = GetComponent<GameManager>();
    }

    private void Update()
    {
        // Read pause
        if (pauseButton.action.WasPressedThisFrame())
        {
            Debug.Log("Toggle");
            TogglePause(true);
        }
    }

    [SerializeField] private GameObject pauseMenu;

    public void TogglePause(bool showPauseMenu)
    {
        if (!gameManager.CanPause) return;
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
