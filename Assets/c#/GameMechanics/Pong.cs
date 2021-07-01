using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pong : MonoBehaviour {

    public float initSpeed = 5;
    public float curSpeed = 0;
    public float speedAccel = 0.1f;
    public float maxSpeed = 30;
    public float turnFactor = 0.005f;
    public Vector3 initial_dir = new Vector3(1, 0, 0);
    public float waiting_time = 3f;
    private bool ball_start = false;
    private Vector3 initPos;
    private GameObject last_toucher;
    private Rigidbody2D rb;
    private Vector3 dir;
    private List<BuffCarrier> buffCarriers;

    private string last_collider = "";

    public void SetDir(Vector3 newDir) {
        dir = newDir;
    }

	// Use this for initialization
	void Start () {
        rb = GetComponent<Rigidbody2D>();
        initPos = gameObject.transform.position;
        last_toucher = null;
        this.buffCarriers = new List<BuffCarrier>();
        NewGame();
    }

    private void Update()
    {
        if (ball_start)
            SpeedCkeck();
        else
        {
            waiting_time -= Time.deltaTime;
            if (waiting_time <= 0)
                launch_ball();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.name == last_collider)
            return;

        dir = Vector3.Reflect(dir, collision.contacts[0].normal);
        last_collider = collision.collider.name;
        if (last_collider.Contains("wall") || last_collider.Contains("Pong"))
        {
            return;
        }
        else if (last_collider.Contains("Player"))
        {
            last_toucher = collision.gameObject;
            Rigidbody2D rbPlayer = collision.gameObject.GetComponent<Rigidbody2D>();
            Collider2D colPlayer = collision.collider;
            if (collision.gameObject.transform.rotation.z > 0.1f)
            {

                dir += new Vector3(0, turnFactor * (rb.position.y - rbPlayer.position.y)*2/
                collision.gameObject.GetComponent<BoxCollider2D>().bounds.size.y, 0);
            }
            else
            {
                dir += new Vector3(0, turnFactor * (rb.position.x - rbPlayer.position.x) * 2 /
                collision.gameObject.GetComponent<BoxCollider2D>().bounds.size.x, 0);
            }
            if (this.buffCarriers.Count > 0 && collision.gameObject.GetComponent<Controller>().gameOn)
            {
                foreach (BuffCarrier buffC in this.buffCarriers)
                {
                    last_toucher.GetComponent<BuffManager>().AddBuff(buffC.GetBuffCode());
                }
                ResetPlayerBuffSet();
            }
            // no bounce with angle > 45 degree on paddle
            //if (Mathf.Abs(dir.x) < Mathf.Abs(dir.y))
            //{
            //    dir.y = dir.y > 0 ? Mathf.Abs(dir.x) : -Mathf.Abs(dir.x);
            //}

        }
        else if (last_collider.Contains("block"))
        {
            curSpeed += speedAccel;
        }

        dir += dir.x > 0f ? new Vector3((Random.value) / 5, 0, 0)
                    : new Vector3(-(Random.value) / 5, 0, 0);

        
        if (curSpeed > maxSpeed)
            curSpeed = maxSpeed;
        dir = dir.normalized;
        rb.velocity = dir * curSpeed;
        if (curSpeed > GameManager.gameManager.pongController.cur_max_speed)
        {
            GameManager.gameManager.pongController.cur_max_speed = curSpeed;
            GameManager.gameManager.pongController.SetAllSpeed(curSpeed);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        for (int i = 0; i < 2; i++)
        {
            if (other.gameObject.name == "Check_bar_" + i)
                GameManager.gameManager.DecreaseLife(i);
            Invoke("EndBall",2);
        }
    }

    public void NewGame() {
        if (!GameManager.gameManager.gameStart)
            return;
        gameObject.transform.position = initPos;
        ResetPlayerBuffSet();
        //dir = GameManager.gameManager.dirs[Random.Range(0, 8)];
        ball_start = false;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
    }

    private void launch_ball() {
        dir = this.initial_dir;
        rb.velocity = dir.normalized * initSpeed;
        curSpeed = initSpeed;
        ball_start = true;
        this.gameObject.GetComponent<BoxCollider2D>().enabled = true;
    }


    public void SpeedCkeck()
    {
        if (rb.velocity.magnitude < 2f)
        {
            EndBall();
        }
        curSpeed = rb.velocity.magnitude;
    }
    public void SpeedChange(float spd)
    {
        rb.velocity = this.dir * spd;
    }

    public void SetMaxSpeed(float newSpeed)
    {
        maxSpeed = newSpeed;
    }

    public void AddBuffToPlayer(int buffcode)
    {
        this.buffCarriers.Add(new BuffCarrier(buffcode));
        gameObject.GetComponent<SpriteRenderer>().color = new Color(255, 0, 0, 255);
    }

    private void ResetPlayerBuffSet()
    {
        gameObject.GetComponent<SpriteRenderer>().color = new Color(255, 255, 255, 255);
        this.buffCarriers.Clear();
    }

    private void EndBall()
    {
        GameManager.gameManager.pongController.OnPongDestroyed(gameObject);
        Destroy(gameObject);
    }

}

