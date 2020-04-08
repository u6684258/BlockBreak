using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class MenuManager : MonoBehaviour {

    public GameObject StartPanel;
    public GameObject SetNetPanel;
    public GameObject SetPaddlePanel;
    public GameObject back;
    public GameObject title;

    private GameManager gameManager;

    public int showPage = 0;

    private GameObject[] panels = new GameObject[3];

    public void Awake()
    {
        panels[0] = StartPanel;
        panels[1] = SetNetPanel;
        panels[2] = SetPaddlePanel;

        try
        {
            gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        }
        catch (Exception e)
        {
            Debug.Log(e);
        }


        for (int i = 0; i < panels.Length; i++)
        {
            if (i != 0)
                panels[i].SetActive(false);
            else
                panels[i].SetActive(true);
        }
        showPage = 0;
        back.SetActive(false);
        title.SetActive(true);
        gameManager.solo = false;
    }

    public void NextPage()
    {
        panels[showPage].SetActive(false);
        showPage++;
        if (showPage > 0)
        {
            back.SetActive(true);
            title.SetActive(false);
        }
        panels[showPage].SetActive(true);

    }

    public void PriviousPage()
    {
        panels[showPage].SetActive(false);
        showPage--;
        panels[showPage].SetActive(true);
        if (showPage <= 0)
        {
            back.SetActive(false);
            title.SetActive(true);
        }

    }

    public void SetOnline()
    {
        gameManager.SetOnline();
        NextPage();
    }
    public void SetOffline()
    {
        gameManager.SetOffline();
        NextPage();
    }

    public void SetSolo()
    {
        gameManager.solo = true;
        NextPage();
    }


    public void SelectPaddle1(int num)
    {
        gameManager.player1PaddleSerialNum = num;
    }

    public void SelectPaddle0(int num)
    {
        gameManager.player0PaddleSerialNum = num;
    }

    public void EndGame() {
        Application.Quit();
    }


}
