using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Controller : MonoBehaviour {

    GameManager gameManager;
    private Rigidbody2D rb;
    public Rigidbody2D rbPong;
    public float speed = 5;
    public float speedChange = 0.5f;
    bool isTouching = false;
    int touchCount = 0;
    int touchID = 999;
    public bool isAI = false;
    private float arenaLength;
    public bool gameOn = true;
    public int playerNum; //0 or 1

    // Use this for initialization
    void Start () {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        rb = GetComponent<Rigidbody2D>();
        SpriteRenderer sp = gameObject.GetComponent<SpriteRenderer>();
        gameManager.SetSprite(sp, playerNum);

    }

    
    void FixedUpdate ()
    {
        if (gameOn)
        {
            if (isAI)
                MakeMove();
            else
                IsTouching();
        }
    }

    void IsTouching()
    {
        if (touchCount != Input.touchCount)
        {
            touchCount = Input.touchCount;
            for (int i = 0; i < Input.touches.Length; i++)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(i).position);
                RaycastHit hit = new RaycastHit();
                if (Physics.Raycast(ray, out hit))
                {
                    if (hit.collider.gameObject.name == "range_" + gameObject.name)
                    {
                        isTouching = true;
                        touchID = i;
                    }
                }
            }
        }
        else
        {
            Touch touch = new Touch();
            if (touchID != 999 && touchID < Input.touchCount)
            {
                touch = Input.GetTouch(touchID);
                //Move object 
                if (isTouching && (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary))
                {
                    Vector2 touchDeltaPosition = touch.deltaPosition;
                    rb.velocity = new Vector3(0, 0, touchDeltaPosition.x * speed);
                }
                if (isTouching && touch.phase == TouchPhase.Ended)
                {
                    isTouching = false;
                    rb.velocity = Vector3.zero;
                }
            }
            else
                rb.velocity = Vector2.zero;

        }
    }

    void MakeMove()
    {
        float currentZ;
        float pongZ;
        if (transform.rotation.z > 0.1f)
        {
            currentZ = rb.position.y;
            pongZ = rbPong.position.y;
            if (pongZ - currentZ > 0.5f)
            {
                rb.velocity = new Vector3(0, speed, 0);
            }
            else if (pongZ - currentZ < -0.5f)
            {
                rb.velocity = new Vector3(0, -speed, 0);
            }
            else
                rb.velocity = new Vector3(0, 0, 0);
        }
        else
        {
            currentZ = rb.position.x;
            pongZ = rbPong.position.x;
            if (pongZ - currentZ > 0.5f)
            {
                rb.velocity = new Vector3(speed, 0, 0);
            }
            else if (pongZ - currentZ < -0.5f)
            {
                rb.velocity = new Vector3(-speed, 0, 0);
            }
            else
                rb.velocity = new Vector3(0, 0, 0);
        }
        speed = rbPong.velocity.magnitude > speed? rbPong.velocity.magnitude/2 : speed;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public void ChangeBarLength(float length)
    {
        Vector3 scale = transform.localScale;
        scale.x = length;
        transform.localScale = scale;
    }

    public void SliderMove(float num)
    {
        if (gameOn)
        {
            float width = M_Arena.ArenaWidth() - gameObject.GetComponent<Collider2D>().bounds.size.y;
            Vector3 temp = gameObject.transform.position;
            temp.y = (num - 0.5f) * width;
            gameObject.transform.position = temp;
        }
    }

    public void GameOver() //TODO: When game over, change paddle to a wall
    {
        gameOn = false; 
        Vector3 a = transform.localScale;
        Vector3 b = transform.position;
        a.x = 4.5f;
        transform.localScale = a;
        if (transform.rotation.eulerAngles.z > 0.5f)
        {
            b.y = 0;
            transform.position = b;
        }
        else
        {
            b.x = 0;
            transform.position = b;
        }
        isAI = false;
    }
}
