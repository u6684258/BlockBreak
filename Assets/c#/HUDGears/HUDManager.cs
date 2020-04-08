using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : MonoBehaviour {

    public bool isPaused = false;
    public bool onSetting = false;
    public Transform UIPanel;
    public Transform SettingMenu;
    public Transform NextLevel;
    public Transform Summary;
    private GameManager gameManager;

    public void Start()
    {
        UIPanel.gameObject.SetActive(false);
        SettingMenu.gameObject.SetActive(false);
        NextLevel.gameObject.SetActive(false);
        Summary.gameObject.SetActive(false);
        gameManager = FindObjectOfType<GameManager>();
        gameManager.HUD = this;

    }


    public void Pause()
    {
        if (gameManager.gameStart)
        {
            isPaused = !isPaused;
            OnPause();
        }
    }

    public void OnPause()
    {
        if (isPaused)
        {
            Time.timeScale = 0;
            UIPanel.gameObject.SetActive(true);

        }
        else
        {
            Time.timeScale = 1;
            UIPanel.gameObject.SetActive(false);
            SettingMenu.gameObject.SetActive(false);

        }
    }

    public void UnPause()
    {
        isPaused = false;
        OnPause();
    }

    public void OnSettings()
    {
        if (!onSetting)
        {
            onSetting = !onSetting;
            UIPanel.gameObject.SetActive(false);
            SettingMenu.gameObject.SetActive(true);
        }
        else
        {
            onSetting = !onSetting;
            UIPanel.gameObject.SetActive(true);
            SettingMenu.gameObject.SetActive(false);
        }
    }

   public void GoNextLevel()
    {
        Time.timeScale = 0;
        if (gameManager.level < gameManager.totalLevels)
            { NextLevel.gameObject.SetActive(true); }
        else if (gameManager.level == gameManager.totalLevels)
        {
            ShowGameSummary();
        }
    }

    public void GoNextLevelOff()
    {
        NextLevel.gameObject.SetActive(false);
        gameManager.NextLevel();
        UnPause();
    }

    public void ShowGameSummary()
    {
        Time.timeScale = 0;
        Text text = this.Summary.Find("summary").GetComponent<Text>();
        text.text = string.Format("Level completed: {0}\n" +
        	                      "Score: {1}\n", gameManager.level, gameManager.score);
        Summary.gameObject.SetActive(true);
    }
}
