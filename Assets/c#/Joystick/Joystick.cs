//using UnityEngine.UI;
//using System;
//using UnityEngine;
//using UnityEngine.EventSystems;
//using System.Collections;
///// <summary>
///// 虚拟摇杆具体的相关事件，相关操作
///// </summary>
//public class Joystick : MonoBehaviour
//{
//    //事件
//    public Action OnTouchDown;
//    public Action<JoystickData> OnTouchMove;
//    public Action OnTouchUp;
//    //Untiy 指定参数
//    public GameObject joystick;//移动对象
//    public BuffUI shootBuff;
//    public Image image;
//    public float joystickRadius = 200.0f;//移动半径（UGUI像素）
//    public Rect touchArea = new Rect(0, 0, 1f, 1f);//0~1
//    //data
//    public JoystickData data = new JoystickData();
//    private int touchID = -1;
//    private int touchCount = 0;
//    private Vector3 touchOrigin;//按下原点（Input.mousePosition）
//    private float scaleFactor;//Screen 2 Canvas 的转换因子
//    private Transform self;
//    private Vector3 selfDefaultPosition;
//    private Vector3 joystickDefaultLocalPos;//control的默认位置
//    private bool isStarted = false;
//    private bool isOnArea = false;//是否点击在区域上
//    private bool isDragged = false;//是否正在拖拽
//    public bool m_enabled = false;//false = 看得见，无法操作
//    public bool m_visible = false;//false = 看不见，可以操作
//    public bool locked = false;//锁定self位置
//    // Use this for initialization
//    void Start()
//    {
//        self = transform;
//        selfDefaultPosition = self.position;
//        //获取转换系数
//        Canvas canvas = joystick.GetComponentInParent<Canvas>();
//        scaleFactor = canvas.scaleFactor;
//        //转换touchArea
//        if (touchArea.width > 1 || touchArea.height > 1)
//        {
//            touchArea.x = touchArea.x * scaleFactor / Screen.width;
//            touchArea.y = touchArea.y * scaleFactor / Screen.height;
//            touchArea.width = touchArea.width * scaleFactor / Screen.width;
//            touchArea.height = touchArea.height * scaleFactor / Screen.height;
//        }
//        joystickDefaultLocalPos = joystick.transform.localPosition;
//        isStarted = true;
//        touchID = 999;
//        enabled = m_enabled;
//        visible = m_visible;
//    }

//    public void OnDisable()
//    {
//        if (isStarted)
//            Reset();
//    }
//    // Update is called once per frame
//    void Update()
//    {
//        if (!m_enabled)
//        {
//            m_enabled = shootBuff.activable;
//            return;
//        }

//        if (IsTouching())
//        {
//            Touch touch = Input.GetTouch(touchID);
//            try
//            {
//                if (touch.phase == TouchPhase.Began)
//                    TouchDown();
//                if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
//                    TouchMove();
//                if (touch.phase == TouchPhase.Ended)
//                    TouchUp();
//            }
//            catch (ArgumentException)
//            {
//                isOnArea = false;
//                Reset();
//            }


//        }


//    }
//    private void TouchDown()
//    {
//        //Vector3 touchPosition = Input.mousePosition;
//        //Vector2 touchScreen = new Vector2(
//        //touchPosition.x / Screen.width, touchPosition.y / Screen.height);
//        if (!isOnArea)
//            return;
//        touchOrigin = Input.GetTouch(touchID).position;
//        joystick.transform.position = Input.GetTouch(touchID).position;
        
//        if (OnTouchDown != null)
//        {
//            OnTouchDown();
//            visible = true;
//        }

//    }

//    private void TouchMove()
//    {
//        if (!isOnArea)
//            return;

//        Vector3 origin = touchOrigin / scaleFactor;
//        Vector3 now = Input.GetTouch(touchID).position / scaleFactor;
//        float distance = Vector3.Distance(now, origin);
//        if (distance < 0.01f)
//            return;
//        isDragged = true;
//        Vector3 direction = now - origin;
//        float radians = Mathf.Atan2(direction.y, direction.x);
//        //移动摇杆
//        if (joystick != null)
//        {
//            if (distance > joystickRadius)
//                distance = joystickRadius;
//            float mx = Mathf.Cos(radians) * distance;
//            float my = Mathf.Sin(radians) * distance;
//            Vector3 uiPos = joystickDefaultLocalPos;
//            uiPos.x += mx;
//            uiPos.y += my;
//            joystick.transform.localPosition = uiPos;
//        }
//        //派发事件
//        if (OnTouchMove != null)
//        {
//            data.power = distance / joystickRadius;
//            data.radians = radians;
//            data.angle = radians * Mathf.Rad2Deg;
//            data.angle360 = data.angle < 0 ? 360 + data.angle : data.angle;
//            OnTouchMove(data);
//        }
//    }
//    private void TouchUp()
//    {
//        if (!isOnArea)
//            return;
//        Reset();
//        if (OnTouchUp != null)
//        {
//            OnTouchUp();
//            visible = false;
//        }

//    }
//    /// <summary>
//    /// 重置状态
//    /// </summary>
//    public void Reset()
//    {
//        isOnArea = false;
//        isDragged = false;
//        touchID = 999;
//        ReplaceImmediate();
//    }
//    /// <summary>
//    /// 立即复位
//    /// </summary>
//    public void ReplaceImmediate()
//    {
//        if (!locked)
//            self.position = selfDefaultPosition;
//        joystick.transform.localPosition = joystickDefaultLocalPos;
//    }
//    /// <summary>
//    /// 启用开关（SetActive是彻底看不见，这个是看得见但是无法操作）
//    /// </summary>
//    public new bool enabled
//    {
//        get { return m_enabled; }
//        set
//        {
//            m_enabled = value;
//            if (isStarted)
//            {
//                Reset();
//            }
//        }
//    }
//    public bool visible
//    {
//        get { return m_visible; }
//        set
//        {
//            m_visible = value;
//            if (isStarted)
//            {
//                self.GetComponent<Image>().enabled = m_visible;
//                joystick.GetComponent<Image>().enabled = m_visible;
//            }
//        }
//    }

//    public void SetTouchID(Touch intouch)
//    {
//        this.touchID = intouch.fingerId;
//    }

//    public bool IsTouching()
//    {
//        if (touchCount == Input.touchCount)
//            return isOnArea;
//        {
//            touchCount = Input.touchCount;
//            Vector2 b = Camera.main.WorldToScreenPoint(transform.position);
//            for (int i = 0; i < Input.touches.Length; i++)
//            {
//                Vector2 a = (Input.GetTouch(i).position);
//                if ((a - b).magnitude < 50f)
//                {
//                    isOnArea = true;
//                    touchID = Input.touches[i].fingerId;
//                    return true;
//                }
//            }
//            isOnArea = false;
//            return false;
//        }
//    }
//}