using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{

    public static GameManager instance;

    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private GameObject GameOverUI;
    [SerializeField] private EnemySpawner enemySpawaner;

    private bool isRunning = false;
    private int score = 0;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(this);
        }

        instance = this;
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        isRunning = true;
        score = 0;
        enemySpawaner.StartSpawning();
    }

    public void AppendScore(int value)
    {
        score += value;
        scoreText.text = score.ToString();
    }

    public void DisplayHealth(int value)
    {
        healthText.text = value.ToString();
    }

    public void GameOver()
    {
        isRunning = false;
        GameOverUI.SetActive(true);
        AudioManager.instance.PlaySFX("gameOver");
    }

    public bool IsRunning()
    {
        return isRunning;
    }
}
