using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Score : MonoBehaviour {

    public int player;
    public GameObject lifepoints;
    private GameObject heart;


	// Use this for initialization
	void Start () {
        heart = (UnityEngine.GameObject)Resources.Load("prefabs/lifepoint");
        lifepoints = this.gameObject;
        initialzeHeart();
        UpdateText();
	}
	

    public void UpdateText() {
        int point = GameManager.gameManager.lifes[player];
        ChangeHeart(point);
        if (GameManager.gameManager.lifes[player] <= 0)
        {
            GameObject.Find("Player" + player).GetComponent<Controller>().GameOver();
        }

    }

    public void ChangeHeart(int point)
    {
        int diff = lifepoints.transform.childCount - point;
        if (diff > 0)
        {
            for (int i = 0; i < diff; i++)
            {
                Destroy(lifepoints.transform.GetChild(i).gameObject); 
            }
        }
        else if (diff < 0)
        {
            for (int i = 0; i < diff; i++)
            {
                GameObject h = Instantiate(heart);
                h.transform.SetParent(lifepoints.transform);
                h.transform.localScale = new Vector3(1, 1, 1);
            }
        }

    }

    public void initialzeHeart()
    {
        foreach (Transform child in lifepoints.transform)
        {
            Destroy(child.gameObject);
        }
        int point = GameManager.gameManager.lifes[player];
        for (int i = 0; i < point; i++)
        {
            GameObject h = Instantiate(heart);
            h.transform.SetParent(lifepoints.transform);
            h.transform.localScale = new Vector3(1, 1, 1);
        }
    }
}
