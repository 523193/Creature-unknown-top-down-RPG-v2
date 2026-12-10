using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static float gameTimer;
    public static bool startText;
    public static int gems;
    public static int score;


    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI objectiveText; //info text for the player


    void Start()
    {
        gameTimer = 2+60;
        startText = true;
        gems = 0;
        score = 0;
        
    }

    // Update is called once per frame
    void Update()
    {
        int seconds = (int)gameTimer;
        gameTimer -= Time.deltaTime;
        timerText.text = "Time:" + seconds;
        scoreText.text = "Gems:" + score;

        CheckForTimeEnd();


    }

    void CheckForTimeEnd()
    {
        if (gameTimer <= 0)
        {
            gameTimer = 0;

                
            objectiveText.enabled = true;
            objectiveText.text = "Game Over! Press ENTER to restart";
            startText = true;


        if (Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
        
    }
}
