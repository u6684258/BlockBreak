using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ContinuousLevelManager : MonoBehaviour
{
    public float gap = 0.1f;
    public float block_size_scale = 1f;
    float hardness;
    public float start_x = -4f;
    public float start_y = -4f;
    int num_block_on_x;
    int num_block_on_y;
    int buff_block_count;
    int normal_block_count;
    public int block_limit;
    public float new_block_cooldown = 2f;
    float count = 0;

    private class Point {
        int x;
        int y;
        public Point(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public int get_x()
        {
            return this.x;
        }

        public int get_y()
        {
            return this.y;
        }

        public override bool Equals(object obj)
        {
            var poi = obj as Point;
            if (poi == null) return false;
            return x == poi.x && y == poi.y;
        }
        public override int GetHashCode()
        {
            // reference: https://stackoverflow.com/questions/11742593/what-is-the-hashcode-for-a-custom-class-having-just-two-int-properties
            return x * 31 + y;
        }

    }
    // 0 for none, 1 for normal block, 2 for buff block
    private Dictionary<Point, int> blockMap;
    GameObject block_sprite;

    private void Start()
    {
        this.block_sprite = (UnityEngine.GameObject)Resources.Load("prefabs/blockBox");
        this.hardness = (GameManager.gameManager.score + 0f) / (GameManager.gameManager.max_score + 0f);
        this.buff_block_count = GameManager.gameManager.level;
        GenerateInitialLevel();
        if (this.transform.childCount < 1)
        {
            GameManager.gameManager.OnBlockDestroy(0);
        }
    }

    private void Update()
    {
        if (!GameManager.gameManager.gameStart || buff_block_count + normal_block_count >= block_limit)
            return;
        count -= Time.deltaTime;
        if (count <= 0)
            GenerateNextBlockPos();
    }

    public void OnBlockDestroyed(int type)
    {
        this.hardness = (GameManager.gameManager.score + 0f) / (GameManager.gameManager.totalLevels + 0f);
        this.block_limit = Mathf.Max((int)Mathf.Round(this.hardness * num_block_on_x * num_block_on_y), 9);
        if (type == 0)
            this.normal_block_count--;
        else
            this.buff_block_count--;

    }

    private void GenerateInitialLevel()
    {
        GameObject block = Object.Instantiate(block_sprite);

        float block_size_x = block.GetComponent<Collider2D>().bounds.size.x;
        float block_size_y = block.GetComponent<Collider2D>().bounds.size.y;
        //symmetric about (0, 0, 0)
        num_block_on_x = (int) Mathf.Round(Mathf.Abs(start_x) * 2 / block_size_x);
        num_block_on_y = (int) Mathf.Round(Mathf.Abs(start_y) * 2 / block_size_y);
        float game_maximum_block = num_block_on_x * num_block_on_y;
        block_limit = Mathf.Max((int) Mathf.Round(this.hardness * game_maximum_block), 9);

        blockMap = new Dictionary<Point, int>();
        for (int i = 0; i < num_block_on_x; i++)
        {
            for (int j = 0; j < num_block_on_y; j++)
            {
                if (i > Mathf.Abs(start_x)/2 && i < Mathf.Abs(start_x)*3/2 && j > Mathf.Abs(start_y) / 2 && j < Mathf.Abs(start_y) * 3 / 2)
                    blockMap.Add(new Point(i, j), 1);
                else
                    blockMap.Add(new Point(i, j), 0);
            }
        }
        Object.Destroy(block);
        // generate blocks
        foreach (KeyValuePair<Point, int> pos in blockMap)
        {
            if (pos.Value == 1)
            {
                //block = Object.Instantiate(block_sprite);
                //block.transform.SetParent(this.gameObject.transform);
                //block.transform.localPosition = new Vector3(start_x + pos.Key.get_x() * block_size_x + gap,
                //                                        start_y + pos.Key.get_y() * block_size_y + gap,
                //                                         0);
                //block.transform.localScale = new Vector3(1, 1, 1) * block_size_scale;
                //normal_block_count++;
                GenerateBlock(pos.Key);
            }
        }
        buff_block_count = 0;
        count = new_block_cooldown;
    }

    private void GenerateBlock(Point pos)
    {

        GameObject block = Object.Instantiate(block_sprite);
        float block_size_x = block.GetComponent<Collider2D>().bounds.size.x;
        float block_size_y = block.GetComponent<Collider2D>().bounds.size.y;
        block.transform.SetParent(this.gameObject.transform);
        block.transform.localPosition = new Vector3(start_x + pos.get_x() * block_size_x + gap,
                                                    start_y + pos.get_y() * block_size_y + gap,
                                                     0);
        block.transform.localScale = new Vector3(1, 1, 1) * block_size_scale;
        block.GetComponent<Blocks>().intialize(Random.Range(-1, 2));
        normal_block_count++;
       
    }

    public void GenerateNextBlockPos()
    {
        Point pos = null;
        int n = 0;
        while (n < 5)
        {
            pos = new Point(Random.Range(0, num_block_on_x), Random.Range(0, num_block_on_y));
            if (blockMap.ContainsKey(pos) && blockMap[pos] == 0)
            {
                blockMap[pos] = 1;
                GenerateBlock(pos);
                break;
            }
            n++;
        }
        new_block_cooldown -= 1/GameManager.gameManager.max_score;
        count = new_block_cooldown;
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
