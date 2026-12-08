using UnityEngine;

// 挂在用了 DissolveGraph（Shader Graph）材质的物体上，Play 后自动从 0 烧到 1 再烧回来
// 注意：属性 Reference 名必须是 _Dissolve（与 Shader Graph 属性一致）
[RequireComponent(typeof(Renderer))]
public class DissolveAnimator : MonoBehaviour
{
    public float speed = 0.4f; // 每秒阈值涨多少，0.4 ≈ 2.5 秒烧完

    private Material _mat;

    void Start()
    {
        // .material 会克隆一份实例，避免改到共享材质
        _mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        _mat.SetFloat("_Dissolve", Mathf.PingPong(Time.time * speed, 1f));
    }
}
