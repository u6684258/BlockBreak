//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;

//public class BuffUI : MonoBehaviour {

//    public float coolDown;
//    public float curTime = 0;
//    public int buffCode;
//    public GameObject target;
//    public bool activable;
//    public bool coolable;
//    private bool isDown = false;
//    public BuffKeyType buffKeyType;
//    public float speed;
//    public GameObject carrier;
//    public Image mask;
//    public Text countDown;

//    void Start()
//    {
//        if (activable)
//            mask.fillAmount = 0;
//        countDown.text = "";
//    }

//    private void Update()
//    {
//        if (coolable && !activable)
//        {
//            if (curTime < coolDown)
//            {
//                curTime += Time.deltaTime;
//                mask.fillAmount = 1 - (curTime / coolDown);
//                countDown.text = ((coolDown-curTime)).ToString("f2");
//            }
//            else
//            {
//                activable = true;
//                mask.fillAmount = 0;
//                countDown.text = "";
//                curTime = 0;
//            }

//        }
//    }

//    public void OnPress()
//    {
//        if (activable && buffKeyType == BuffKeyType.ClickBuff)
//        {
//            BuffManager manager = target.GetComponent<BuffManager>();
//            manager.AddBuff(buffCode);
//            activable = false;
//        }
//        else if (activable && buffKeyType == BuffKeyType.ShootBuff)
//        {
//            isDown = true;
//        }
//        else if (activable && buffKeyType == BuffKeyType.ScatterBuff)
//        {
//            ScatterShoot(3);
//            activable = false;
//        }
//    }


//    public void shoot(Vector3 dir)
//    {
//        GameObject shot = Instantiate(carrier, target.transform.position + new Vector3(0, 0.5f, 0), Quaternion.Euler(0, 0, 0));
//        shot.GetComponent<Rigidbody2D>().velocity = dir.normalized * speed;
//        shot.GetComponent<BuffCarrier>().AddBuff(buffCode);

//    }

//    public void ScatterShoot(int num)
//    {

//        for (int i = 1; i <= num; i++)
//        {
//            float angle = Mathf.PI / (num+1) * i;
//            GameObject shot = Instantiate(carrier, target.transform.position + new Vector3(0, 0.5f, 0), Quaternion.Euler(0, 0, 0));
//            Vector3 dir = new Vector3(speed * Mathf.Cos(angle), speed * Mathf.Sin(angle), 0);
//            shot.GetComponent<Rigidbody2D>().velocity = dir;
//            shot.GetComponent<BuffCarrier>().AddBuff(buffCode);
//        }
//    }

//    public void PlaceTheBlock(Vector3 position)
//    {
//        BuffManager manager = target.GetComponent<BuffManager>();
//        Buff buff = Buff.NewBuff(buffCode, null);
//        buff.position = position;
//        manager.AddBuff(buff);
//        activable = false;
//    }

//    public void SetBuff(int buffCode)
//    {
//        this.buffCode = buffCode;
//        Buff buff = Buff.NewBuff(buffCode, null);
//        this.coolDown = buff.coolDown;
//        this.target = GameObject.Find("Player1");
//        activable = true;
//        coolable = true;
//        buffKeyType = buff.buffKeyType;
//        speed = Mathf.Max(GameObject.Find("Pong").GetComponent<Rigidbody2D>().velocity.magnitude, 5);
//        if (buff.buffKeyType == BuffKeyType.ShootBuff || buff.buffKeyType == BuffKeyType.ScatterBuff)
//            carrier = (GameObject)Resources.Load("Carrier");
//        else if (buff.buffKeyType == BuffKeyType.PlaceBuff)
//        {
//            carrier = buff.obj;
//        }

//    }

//}

