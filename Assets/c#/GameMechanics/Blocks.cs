using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blocks : MonoBehaviour
{
    int score = 1;
    int break_count = 1;
    int buff_block = 0;
    BuffCarrier buffCarrier;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void intialize(int buff_code)
    {
        this.buffCarrier = new BuffCarrier();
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
            buffCarrier.AddBuff(Random.Range(2,3));
        }
        SpriteRenderer spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = buff_texture;
        //spriteRenderer.sprite = Sprite.Create(buff_texture, new Rect(0, 0, buff_texture.width, buff_texture.height), Vector2.zero);
        SetScore(2);
        SetBreakCount(2);
    }

    public void SetBreakCount(int breakCount)
    {
        this.break_count = breakCount;
    }
    public void SetScore(int score)
    {
        this.score = score;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        this.break_count--;
        if (this.break_count <= 0){
            if (buff_block != 0)
            {
                buffCarrier.OnTrigger(collision.collider);
            }
            GameManager.gameManager.OnBlockDestroy(score);
            Destroy(gameObject);
        }
    }
}
