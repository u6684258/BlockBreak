using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int numOfLife = 5;
    public int level = 1;
    public int totalLevels = 10;
    public int max_score = 10;
    public bool solo = false;
    public int[] lifes = {3,3};
    public Vector3[] dirs = {new Vector3(1,0,0), new Vector3(-1, 0, 0), new Vector3(-1, -1, 0),
        new Vector3(1,1,0),new Vector3(1,0.5f,0),new Vector3(-1,0.5f,0),
        new Vector3(1,-0.5f,0),new Vector3(-1,-0.5f,0)};
    private Transform blocks;
    public HUDManager HUD;
    private int perkChoice;
    public int score = 0;
    public bool isOnline = false;
    public int player0PaddleSerialNum = 0;
    public int player1PaddleSerialNum = 0;
    public PongController pongController;

    public bool gameStart = true;


    public static GameManager gameManager;

    private void Awake()
    {
        if (gameManager == null)
            gameManager = this;

        else if (gameManager != this)
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    public void NewGame()
    {
        SceneManager.LoadScene(1);
        SetLife(numOfLife);
        level = 1;
        score = 0;
        gameStart = true;

    }

    public void SetLife(int life)
    {
        numOfLife = life;
        for (int l = 0; l < lifes.Length; l++)
        {
            lifes[l] = life;
        }
        if (solo)
            lifes[1] = 0;
    }

    public void SetSprite(SpriteRenderer sp, int playerNum)
    {
        int spriteNum = playerNum == 0 ? player0PaddleSerialNum : player1PaddleSerialNum;
        Sprite spriteA = Resources.Load<Sprite>("paddles/" + spriteNum);
        sp.sprite = spriteA;
    }


    public void DecreaseLife(int playerCode)
    {   
        if (gameStart)
            lifes[playerCode]--;

        Score[] txt = FindObjectsOfType<Score>();
        foreach (Score x in txt)
        {
            if (x.player == playerCode)
                x.UpdateText();
        }
        if (gameStart)
            CheckGameOver();
    }


    public void BackToMainMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1;
    }

    public void SetOnline()
    {
        isOnline = true;
    }

    public void SetOffline()
    {
        isOnline = false;
    }

    public void OnBlockDestroy(int score_in)
    {
        blocks = GameObject.FindWithTag("Respawn").transform;
        this.score += score_in;
        //if (gameStart && blocks.childCount <= 1)
        //{
        //    gameStart = false;
        //    HUD.GoNextLevel();
        //}
        if (gameStart && score >= max_score)
        {
            // game over
            gameStart = false;
            HUD.ShowGameSummary();
        }
    }

    public void SetPerkChoice(int i)
    {
        this.perkChoice = i;
    }

    public void NextLevel()
    {
        this.level++;
        GameObject.FindWithTag("Respawn").GetComponent<LevelManager>().GenerateLevel();
        gameStart = true;
        GameObject.Find("Pong").GetComponent<Pong>().NewGame();
    }

    public void CheckGameOver()
    {
        //int overCount = 0;
        //for (int i = 0; i < lifes.Length; i++)
        //{
        //    if (lifes[i] == 0)
        //        overCount++;
        //}
        if (lifes[0] == 0 && lifes[1] == 0)
        {
            gameStart = false;
            HUD.ShowGameSummary();
        }
    }

}
