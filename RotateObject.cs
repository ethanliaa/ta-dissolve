using UnityEngine;

// 录制用：让物体缓慢自转，方便拍破洞和剪影
public class RotateObject : MonoBehaviour
{
    public Vector3 axis = Vector3.up;
    public float speed = 45f; // 度/秒

    void Update()
    {
        transform.Rotate(axis, speed * Time.deltaTime);
    }
}
