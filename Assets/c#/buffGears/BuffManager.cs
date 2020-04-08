using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffManager : MonoBehaviour
{

    public List<Buff> CurrentBuffs = new List<Buff>();

    void Update()
    {
        if (Time.timeScale < 0.01f)
            return;

        foreach (Buff buff in CurrentBuffs.ToArray())
        {
            if (!buff.IsInfinite)
            {
                buff.Tick(Time.deltaTime);
            }
            if (buff.IsFinished)
            {
                CurrentBuffs.Remove(buff);
            }
        }
    }

    public void AddBuff(Buff buff)
    {
        CurrentBuffs.Add(buff);
        buff.Activate();
    }

    public void AddBuff(int buffCode)
    {
        Buff buff = Buff.NewBuff(buffCode, gameObject);
        CurrentBuffs.Add(buff);
        buff.Activate();
    }
}
