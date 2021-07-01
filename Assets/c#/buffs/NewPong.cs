using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewPong : Buff
{
    public NewPong(float coolDown, float duration, GameObject obj) : base(coolDown, duration, obj)
    {
        this.buffKeyType = BuffKeyType.OtherBuff;
    }

    public override void Activate()
    {
        
    }

    public override void Continue()
    {
        
    }

    public override void End()
    {
        
    }
}
