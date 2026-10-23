using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;


public class GameManager : MonoBehaviour
{
    //Ref: https://youtu.be/bt2NSujQ4yw
    private bool isGameOver = false;
    private bool isGamePaused = false;
    private bool isGameWon = false;

    [SerializeField] GameObject pauseOverlay;
    [SerializeField] GameObject gameOverOverlay;
    [SerializeField] GameObject gameWonOverlay;

    AudioSource winMusic;

    private InputAction pause;

    private IEnumerator OnWinMusic()
    {
        yield return new WaitForSecondsRealtime(3f);
        winMusic.Play();
    }
    void Start()
    {
        pause = InputSystem.actions.FindAction("Pause");
        winMusic = GetComponent<AudioSource>();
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

        Debug.Log($"Update on: {gameObject.name}, ID: {GetEntityId()} | Game Over: {isGameOver}");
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
        if (isGameOver || isGameWon) return;

        isGameWon = true;
        StartCoroutine(OnWinMusic());
    }

    public void LoseGame()
    {
        Debug.Log($"LoseGame called on: {gameObject.name}, ID: {GetEntityId()}");
        if (!isGameWon)
        {
            isGameOver = true;
        }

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
