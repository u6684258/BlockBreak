using UnityEngine;
using System.Collections;

public class BarLengthChange : Buff
{

    private Vector3 scl;
    float scale;

    public BarLengthChange(float coolDown, float duration, GameObject obj, float scale) : base(coolDown, duration, obj)
    {
        this.scale = scale;
        this.buffKeyType = BuffKeyType.BarBuff;
    }

    public override void Activate()
    {
        scl = obj.transform.localScale;
        obj.GetComponent<Controller>().ChangeBarLength(scl.x * scale);
    }

    public override void Continue() //TODO: add some hint before end
    { }

    public override void End()
    {
        if (obj.GetComponent<Controller>().gameOn && obj.transform.localScale.x > scl.x)
            obj.GetComponent<Controller>().ChangeBarLength(scl.x);
    }
}
