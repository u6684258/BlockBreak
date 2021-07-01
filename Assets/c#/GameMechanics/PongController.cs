using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PongController : MonoBehaviour
{
    GameObject pong_sprite;
    float all_pong_speed = 0;
    float all_pong_max_speed = 30;
    List<GameObject> Pongs = new List<GameObject>();
    public float cur_max_speed = 0;
    public Vector3 init_pong_0_pos = new Vector3(-6, 0, 0);
    public Vector3 init_pong_1_pos = new Vector3(6, 0, 0);
    // Start is called before the first frame update
    void Start()
    {
        pong_sprite = (UnityEngine.GameObject)Resources.Load("prefabs/Pong");
        GeneratePong(init_pong_0_pos.x, init_pong_0_pos.y);
        GeneratePong(init_pong_1_pos.x, init_pong_1_pos.y);
        foreach (GameObject pong in Pongs)
        {
            pong.GetComponent<Pong>().SetMaxSpeed(all_pong_max_speed);
        }
        cur_max_speed = Pongs[0].GetComponent<Pong>().initSpeed;
        GameManager.gameManager.pongController = this;
    }


    public void GeneratePong(float pos_x, float pos_y)
    {
        GameObject pong = Instantiate(pong_sprite);
        pong.transform.position = new Vector3(pos_x, pos_y, 0);
        Pongs.Add(pong);
        if (cur_max_speed > pong.GetComponent<Pong>().initSpeed)
        {
            pong.GetComponent<Pong>().initSpeed = cur_max_speed;
        }
    }

    public void SetAllSpeed(float speed)
    {
        foreach(GameObject pong in Pongs)
        {
                pong.GetComponent<Pong>().SpeedChange(speed);
        }
    }

    public void OnPongDestroyed(GameObject gameObject)
    {
        Pongs.Remove(gameObject);
        if (Pongs.Count >= 2)
            return;
        int random = Random.Range(0, 2);
        if (random < 1)
            GeneratePong(init_pong_0_pos.x, init_pong_0_pos.y);
        else
            GeneratePong(init_pong_1_pos.x, init_pong_1_pos.y);
    }
}
