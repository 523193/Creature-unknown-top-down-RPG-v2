using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using JetBrains.Annotations;
using System.Runtime.CompilerServices;
public class Enemyv2counter : MonoBehaviour
{
    public static bool startText;
    [SerializeField]

    public TMP_Text scoreText;

    [SerializeField]
    private static int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GetComponent<TMP_Text>();
        startText = true;

    }

    // Update is called once per frame
    void Update()
    {
        string text = "Gems:" + (score); 

        scoreText.text = "Gems: " + score.ToString(); 

        if (Enemyv2counter.startText == true)
        {
            score = 0;
        }


        if (Manager.gems > 0)
        {
            AddScore(Manager.gems);
            Manager.gems = 0;
        }
        else if (Manager.gems < 0)
        {
            AddScore(Manager.gems);
            Manager.gems = 0;
        }
        else
        {
            AddScore(0);
        }


    }

    public static void AddScore(int gemPoint)
    {
        score += gemPoint;
    }
} 
