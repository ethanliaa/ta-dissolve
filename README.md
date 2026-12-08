# Unity 溶解效果 · 配套脚本与噪声图

《TA 效果库》EP01 溶解教程的配套文件。Shader Graph 在视频里逐节点连，这里放两个 C# 脚本和一张程序化噪声图。

## 文件

| 文件 | 用途 |
| --- | --- |
| `DissolveAnimator.cs` | 挂在用了 Dissolve 材质的物体上，Play 后自动把 `_Dissolve` 从 0 烧到 1 再烧回来（约 2.5 秒一轮） |
| `RotateObject.cs` | 录制用：让物体缓慢自转，方便看破洞和剪影 |
| `noise.png` | 溶解用的噪声图，接到 Shader Graph 的噪声采样 |

## 用法

1. Unity 2022.3 LTS + URP 工程。
2. 把两个 `.cs` 拖进工程，`noise.png` 拖进 Assets。
3. Shader Graph 里属性名用 `_Dissolve`（Reference），把 `DissolveAnimator` 挂在物体上即可。
4. `RotateObject` 可选，挂上去调 `speed` / `axis`。

视频：https://www.bilibili.com/video/BV1stCFzKE6E

仅供学习使用。
