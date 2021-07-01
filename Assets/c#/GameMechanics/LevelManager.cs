using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelManager: MonoBehaviour
{

    float gap = 0.1f;
    float block_size_scale = 1f;
    float hardness;
    float start_x;
    float start_y;
    int buff_block_count;
    GameObject block_sprite;
    Texture2D buff_texture;
    Texture2D debuff_texture;

    private void Start()
    {
        this.block_sprite = (UnityEngine.GameObject)Resources.Load("prefabs/blockBox");
        this.hardness = (GameManager.gameManager.level+0f) / (GameManager.gameManager.totalLevels+0f);
        this.start_x = -4f;
        this.start_y = -4f;
        this.buff_block_count = GameManager.gameManager.level;
        buff_texture = Resources.Load("textures/block2_buff") as Texture2D;
        debuff_texture = Resources.Load("textures/block2_debuff") as Texture2D;
        GenerateLevel();
        if (this.transform.childCount < 1)
        {
            GameManager.gameManager.OnBlockDestroy(0);
        }
    }

    public void GenerateLevel()
    {

        GameObject block = Object.Instantiate(block_sprite);

        float block_size_x = block.GetComponent<Collider2D>().bounds.size.x;
        float block_size_y = block.GetComponent<Collider2D>().bounds.size.y;

        //symmetric about (0, 0, 0)
        float num_block_on_x = Mathf.Round(Mathf.Abs(start_x) * 2 / block_size_x);
        float num_block_on_y = Mathf.Round(Mathf.Abs(start_y) * 2 / block_size_y);
        float game_maximum_block = num_block_on_x * num_block_on_y;
        float total_blocks = Mathf.Round(this.hardness * game_maximum_block);

        int block_count = 0;
        //generate random positions
        List<int> all_places = new List<int>();
        List<int> placements = new List<int>();
        List<int> buff_place = new List<int>();
        for (int n = 0; n < game_maximum_block; n++)
        {
            all_places.Add(n);
        }

        for (int y = 0; y < total_blocks; y++)
        {
            int pos = Random.Range(0, all_places.Count);
            placements.Add(all_places[pos]);
            all_places.RemoveAt(pos);
        }

        this.buff_block_count = Mathf.RoundToInt(total_blocks);
        for (int z = 0; z <= buff_block_count; z++)
        {
            int pos = Random.Range(0, placements.Count);
            buff_place.Add(placements[pos]);
        }
        Object.Destroy(block);
        for (int i = 0; i < num_block_on_x; i++)
        {
            for (int j = 0; j < num_block_on_y; j++)
            {
                if (placements.Contains(block_count))
                {
                    block = Object.Instantiate(block_sprite);
                    block.transform.SetParent(this.gameObject.transform);
                    block.transform.localPosition = new Vector3(start_x + i * block_size_x + gap, 
                                                            start_y + j * block_size_y + gap,
                                                             0);
                    block.transform.localScale = new Vector3(1, 1, 1);
                    if (buff_place.Contains(block_count))
                        block.GetComponent<Blocks>().intialize(Random.Range(0, 2));
                    else
                        block.GetComponent<Blocks>().intialize(-1);
                }
                block_count++;
                if (block_count >= game_maximum_block)
                {
                    return;
                }
            }
        }


    }


}
