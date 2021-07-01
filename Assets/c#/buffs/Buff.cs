using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Buff
{
    public float coolDown;
    public BuffKeyType buffKeyType;
    protected float duration;
    public GameObject obj;
    public Vector3 position;
    public bool IsInfinite;
    public bool IsFinished
    {
        get { return duration <= 0.01f && !IsInfinite ? true : false; }
    }

    public Buff(float coolDown, float duration, GameObject obj)
    {
        this.coolDown = coolDown;
        this.duration = duration;
        this.obj = obj;
    }

    public void Tick(float delta)
    {
        duration -= delta;
        if (IsFinished)
            End();
        else
            Continue();
    }

    public abstract void Activate();
    public abstract void Continue();
    public abstract void End();


    /**
     * @param name="buffCode" buff code
     * @param param name="obj" the object whose BuffManager will be used
     * 
     * To regeist a new buff:
     * 1.create Buff childern class;
     * 2.add configures here;
     * 3.make new UI toggle on Start;
     * 4.fix Canvas in Start;
     * 5.check up;
     **/ 
    public static Buff NewBuff(int buffCode, GameObject obj)
    {
        Buff buff;
        switch (buffCode)
        {
            /*
             * 0: pong speed up 1
             */
            case (0): 
                buff = new PongSpeedChange(0f, 1f, obj, 1f);
                break;
            /*
            * 1: pong speed down 1
            */
            case (1):
                buff = new PongSpeedChange(0f, 1f, obj, -1f);
                break;
            /*
            * 2: bar length increase by 10%, temporary
            */
            case (2):
                buff = new BarLengthChange(0f, 2f, obj, 1.1f);
                break;

           /*
           * 2: new pong
           */
            case (3):
                buff = new NewPong(0f, 2f, obj);
                break;
            default:
                buff = new PongSpeedChange(0f, 0f, obj, 0f);
                break;

        }

        return buff;
    }

    public static BuffKeyType GetType(int buffCode)
    {
        Buff buff = NewBuff(buffCode, null);
        return buff.buffKeyType;
    }
}


/**
 * To reigist a new BuffKeyType:
 * 1.here
 * 2.check Scripts of Joystick, BuffUI, JoystickManager
 * 3.create prefab
 * 4.fix HUDManager
 * 5.check
 **/ 

public enum BuffKeyType
{
    PongBuff,
    BarBuff,
    Perk,
    OtherBuff
}


