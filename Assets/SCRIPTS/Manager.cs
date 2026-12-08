using TMPro;
using UnityEngine;

public class Manager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static float gameTimer;
    public static bool startText;

    public TextMeshProUGUI timerText;

    void Start()
    {
        gameTimer = 4 * 60;
        startText = true;
        
    }

    // Update is called once per frame
    void Update()
    {
        timerText.text = "Time left:" + gameTimer;

        gameTimer -= Time.deltaTime;
        
    }
}
