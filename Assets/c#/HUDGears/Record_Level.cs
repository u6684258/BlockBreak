using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Record_Level : MonoBehaviour
{
    public Text text;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //text.text = "Level: " + GameManager.gameManager.level;
        text.text = "Try to reach score " + GameManager.gameManager.max_score + " !";
    }
}
