using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public static float slowBulletSpeedMultiplier = 1f;

    public static float StopItemTimer = 3f;
    public static float StopBuffTimer;

    public float slowBulletBuffTimer;


    public GameObject gameOverText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI recordText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI bombText;
    public TextMeshProUGUI pauseText;

    public bool pause;


    private float surviveTime;
    private bool isGameOver;

    private void Start()
    {
        surviveTime = 0f;
        isGameOver = false;
        pause = false;

        gameOverText.SetActive(false);
    }

    private void Update()
    {
        slowBulletSpeedMultiplier = 1;
        if (slowBulletBuffTimer > 0)
        {
            slowBulletBuffTimer -= Time.deltaTime;
            slowBulletSpeedMultiplier = 0.1f;
        }
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
            return;
        }
        if (GameManager.StopBuffTimer > 0)
        {
            GameManager.StopBuffTimer -= Time.deltaTime;
            slowBulletSpeedMultiplier = 0f;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Pause();
        }
        surviveTime += Time.deltaTime;
        timeText.text = $"Time: {surviveTime:f1}";
    }

    public void StopItem()
    {
        GameManager.StopBuffTimer = GameManager.StopItemTimer;
    }
    public void Pause()
    {
        if (pause)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }
        pause = !pause;
        pauseText.gameObject.SetActive(pause);
    }
    public void SetBombUI(int bomb)
    {
        bombText.text = $"Bomb(b): {bomb}";
    }
    public void SetHPUI(int hp)
    {
        hpText.text = $"HP: {hp}";
    }
    public void EndGame()
    {
        isGameOver = true;
        gameOverText.SetActive(true);

        float bestRecord = PlayerPrefs.GetFloat("BestTime");

        if(surviveTime > bestRecord)
        {
            bestRecord = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestRecord);
        }

        recordText.text = $"Best Record: {bestRecord:f1}";
    }
    public void SlowBullet()
    {
        slowBulletBuffTimer = 3f;
    }
}
