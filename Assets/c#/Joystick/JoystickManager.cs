//using System.Collections;
//using UnityEngine;
//public class JoystickManager : MonoBehaviour
//{
//    public Joystick joystick;
//    public Transform moveTarget;
//    public  BuffUI buff;
//    Vector3 direction;
//    // Use this for initialization
//    void Start()
//    {
//        joystick.OnTouchMove += OnJoystickMove;
//        joystick.OnTouchDown += OnJoystickDown;
//        joystick.OnTouchUp += OnJoystickUp;
//    }
//    private void OnJoystickMove(JoystickData joystickData)
//    {
//        direction = new Vector3(Mathf.Cos(joystickData.radians), Mathf.Sin(joystickData.radians), 0);
//        if (buff.buffKeyType == BuffKeyType.ShootBuff)
//        {
//            moveTarget.position = buff.target.transform.position;
//            float dir = (joystickData.angle360 - 90);
//            moveTarget.transform.localRotation = Quaternion.Euler(0, 0, dir);
//        }
//        if (buff.buffKeyType == BuffKeyType.PlaceBuff)
//        {
//            float radius = M_Arena.ArenaWidth()/2;
//            moveTarget.position = direction * radius * joystickData.power;
//        }
//    }

//    private void OnJoystickDown()
//    {
//        moveTarget.gameObject.SetActive(true);
//        if (buff.buffKeyType == BuffKeyType.ShootBuff)
//            moveTarget.position = buff.target.transform.position;
//        if (buff.buffKeyType == BuffKeyType.PlaceBuff)
//            moveTarget.position = new Vector3(0,0,0);
//    }

//    private void OnJoystickUp()
//    {
//        if (buff.buffKeyType == BuffKeyType.ShootBuff)
//            buff.shoot(direction);
//        if (buff.buffKeyType == BuffKeyType.PlaceBuff)
//            buff.PlaceTheBlock(moveTarget.position);
//        moveTarget.gameObject.SetActive(false);
//        joystick.enabled = false;
//        buff.activable = false;
//    }
//}
