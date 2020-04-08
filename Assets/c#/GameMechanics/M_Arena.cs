using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class M_Arena : MonoBehaviour
{

    public float arenaWidth;
    public float arenaLength;
    private Vector3 originScale;
    // Start is called before the first frame update
    void Start()
    {
        arenaWidth = ArenaWidth();
        arenaLength = ArenaLength();
        originScale = gameObject.transform.localScale;
    }

    // Update is called once per frame


    public static float ArenaWidth()
    {
        float lens = 0;
        GameObject leftWall = GameObject.Find("wall_up");
        GameObject rightWall = GameObject.Find("wall_down");
        lens = Mathf.Abs(leftWall.transform.position.y - rightWall.transform.position.y)
             - leftWall.GetComponent<Collider2D>().bounds.size.y;

        return lens;
    }
    public static float ArenaLength()
    {
        float wid = 0;
        GameObject leftWall = GameObject.Find("Check_bar_0");
        GameObject rightWall = GameObject.Find("Check_bar_1");
        wid = Mathf.Abs(leftWall.transform.position.x - rightWall.transform.position.x)
             - leftWall.GetComponent<Collider2D>().bounds.size.x;

        return wid;
    }

    /**
     * dir: 0 = x,
     *      1 = z
     **/
    public void SetArenaScale(float scale, int dir) 
    {
        Vector3 temp = gameObject.transform.localScale;
        if (dir == 0)
        {
            temp.x *= scale;
        }
        else if (dir == 1)
        {
            temp.y *= scale;
        }
        gameObject.transform.localScale = temp;
    }

    public void ResetScale()
    {
        gameObject.transform.localScale = originScale;
    }

}
