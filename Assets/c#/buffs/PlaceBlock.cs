using UnityEngine;
using System.Collections;

public class PlaceBlock : Buff
{
    GameObject block;

    public PlaceBlock(float coolDown, float duration, GameObject obj, int blockCode) : base(coolDown, duration, obj)
    {   
        switch (blockCode)
        {
            case 0:
                this.obj = (GameObject)Resources.Load("blockCircle");
                break;
            case 1:
                this.obj = (GameObject)Resources.Load("blockBox");
                break;
            default:
                this.obj = (GameObject)Resources.Load("blockBox");
                break;
        }

    }

    public override void Activate()
    {
        block = Object.Instantiate(obj, position, Quaternion.Euler(0, 45, 0));
    }

    public override void Continue()
    {
    }

    public override void End()
    {
        Object.Destroy(block);
    }
}
