using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blocks : MonoBehaviour
{
    int score = 1;
    int break_count = 1;
    // 0 for normal, 1 for buff, -1 for debuff
    int buff_block = 0;
    float delay = 0;
    bool initialised = false;
    BuffCarrier buffCarrier;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!GameManager.gameManager.gameStart | !initialised)
            return;
        delay -= Time.deltaTime;
        if (delay <= 0) // TODO: avoid appear when touching a pong
            appear();
    }

    public void intialize(int buff_code)
    {
        if (buff_code >= 0)
        {
            SetScore(2);
            SetBreakCount(2);
            initialise_buff(buff_code);
        }
            
        else
        {
            SetScore(1);
            SetBreakCount(1);
        }

        Prepare_appear(3f);
    }

    private void initialise_buff(int buff_code)
    {
        this.buffCarrier = new BuffCarrier(gameObject);
        Sprite buff_texture;
        if (buff_code == 0)
        {
            //buff_texture = Resources.Load("Textures/block2-buff") as Texture2D;
            buff_texture = Resources.Load<Sprite>("Textures/block2-debuff");
            this.buff_block = 1;
            buffCarrier.AddBuff(1);
        }

        else
        {
            //buff_texture = Resources.Load("Textures/block2-debuff") as Texture2D;
            buff_texture = Resources.Load<Sprite>("Textures/block2-buff");
            this.buff_block = -1;
            buffCarrier.AddBuff(Random.Range(3, 4));
        }
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = buff_texture;
        //spriteRenderer.sprite = Sprite.Create(buff_texture, new Rect(0, 0, buff_texture.width, buff_texture.height), Vector2.zero);

    }

    public void SetBreakCount(int breakCount)
    {
        this.break_count = breakCount;
    }
    public void SetScore(int score)
    {
        this.score = score;
    }

    private void Prepare_appear(float delay)
    {
        this.gameObject.GetComponent<BoxCollider2D>().enabled = false;
        Color origin_color = this.gameObject.GetComponent<SpriteRenderer>().color;
        origin_color.a = origin_color.a / 2;
        this.gameObject.GetComponent<SpriteRenderer>().color = origin_color;

        this.delay = delay;
        this.initialised = true;

    }

    private void appear()
    {
        this.gameObject.GetComponent<BoxCollider2D>().enabled = true;
        Color origin_color = this.gameObject.GetComponent<SpriteRenderer>().color;
        origin_color.a = 255;
        this.gameObject.GetComponent<SpriteRenderer>().color = origin_color;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        this.break_count--;
        if (this.break_count <= 0){
            if (buff_block != 0)
            {
                buffCarrier.OnTrigger(collision.collider);
            }
            GameManager.gameManager.OnBlockDestroy(score);
            this.gameObject.transform.parent.GetComponent<ContinuousLevelManager>().OnBlockDestroyed(buff_block);
            Destroy(gameObject);
        }
    }

    public void AddBuff()
    {
        GameManager.gameManager.pongController.GeneratePong(gameObject.transform.position.x, gameObject.transform.position.y);
    }
}
