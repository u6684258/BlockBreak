using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffCarrier{

    private int buffCode;
    GameObject thisobject;

    public BuffCarrier()
    {

    }

    public BuffCarrier(GameObject gameObject)
    {
        thisobject = gameObject;
    }

    public BuffCarrier(int buffCode)
    {
        this.buffCode = buffCode;
    }

    public void AddBuff(int code)
    {
        buffCode = code;
    }
    public int GetBuffCode()
    {
        return buffCode;
    }

    public void OnTrigger(Collider2D collision)
    {
        switch (Buff.GetType(buffCode))
        {
            case BuffKeyType.PongBuff:
                collision.gameObject.GetComponent<BuffManager>().AddBuff(buffCode);
                break;
            case BuffKeyType.BarBuff:
                collision.gameObject.GetComponent<Pong>().AddBuffToPlayer(buffCode);
                break;
            case BuffKeyType.OtherBuff:
                thisobject.GetComponent<Blocks>().AddBuff();
                break;
            default:
                break;
        }

    }

}
