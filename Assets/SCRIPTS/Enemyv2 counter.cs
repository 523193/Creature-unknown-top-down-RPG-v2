using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using JetBrains.Annotations;
using System.Runtime.CompilerServices;
public class Enemyv2counter : MonoBehaviour
{
    [SerializeField]

    public TMP_Text scoreText;

    [SerializeField]
    private static int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GetComponent<TMP_Text>();

    }

    // Update is called once per frame
    void Update()
    {

        scoreText.text = "Gems: " + score.ToString(); 

    }

    public static void AddScore(int coinPoint)
    {
        score += coinPoint;
    }
} 
