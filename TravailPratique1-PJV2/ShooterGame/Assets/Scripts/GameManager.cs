using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    //Ref: https://youtu.be/bt2NSujQ4yw
    private bool isGameOver = false;
    private bool isGamePaused = false;
    private bool isGameWon = false;

    [SerializeField] GameObject pauseOverlay;
    [SerializeField] GameObject gameOverOverlay;
    [SerializeField] GameObject gameWonOverlay;

    private InputAction pause;
    void Start()
    {
        pause = InputSystem.actions.FindAction("Pause");
    }
    void Update()
    {

        if (pause.WasPressedThisFrame())
        {
            isGamePaused = !isGamePaused;
            if (isGamePaused)
            {
               PauseGame();
            }
            else
            {
                ResumeGame();
            }
        }

        if (isGameOver && !isGamePaused)
        {
            gameOverOverlay.SetActive(true);
        }

        if (isGameWon && !isGamePaused)
        {
            gameWonOverlay.SetActive(true);
        }


    }

    public void WinGame()
    {
        if(!isGameOver)
        isGameWon = true;
    }

    public void LoseGame()
    {
        if (!isGameWon)
            isGameOver = true;
    }

    public void PauseGame()
    {
        gameWonOverlay.SetActive(false);
        gameOverOverlay.SetActive(false);
        Time.timeScale = 0;
        pauseOverlay.SetActive(true);
    }

    public void ResumeGame() 
    {
        Time.timeScale = 1.0f;
        pauseOverlay.SetActive(false);
    }
}
