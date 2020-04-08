using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PongSpeedChange : Buff
{
    private float spd;
    float scale;

    public PongSpeedChange(float coolDown, float duration, GameObject obj,float scale)
                            : base(coolDown, duration,obj){
        this.scale = scale;
        if (duration < 0)
        {
            this.IsInfinite = true;
        }
        this.buffKeyType = BuffKeyType.PongBuff;
    }

    public override void Activate()
    {
        spd = obj.GetComponent<Pong>().curSpeed;
        obj.GetComponent<Pong>().SpeedChange(spd + scale);
    }

    public override void Continue()
    {}

    public override void End()
    {}
}
