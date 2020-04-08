using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ShowNum : MonoBehaviour {

    public Text txt;
    public Slider slider;
    public string texts;

	// Use this for initialization
	
	// Update is called once per frame
	void Update () {
        txt.text = texts + slider.value;
    }
}
