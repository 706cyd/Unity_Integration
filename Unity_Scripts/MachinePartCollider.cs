using UnityEngine;

/// <summary>
/// 挂载在每个可碰撞机床部件上的脚本。
/// 负责检测物理碰撞并向主控制器报告。
/// </summary>
[RequireComponent(typeof(Collider))]
public class MachinePartCollider : MonoBehaviour
{
    [Header("主控制器引用")]
    [Tooltip("场景中唯一的 CNCMachineController 实例")]
    public CNCMachineController controller;

    private Renderer objectRenderer;
    private Color originalColor;
    private bool isColliding = false;

    void Start()
    {
        // 获取并存储初始颜色
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null && objectRenderer.material.HasProperty("_Color"))
        {
            originalColor = objectRenderer.material.color;
        }

        // 自动寻找控制器，如果未手动指定
        if (controller == null)
        {
            controller = FindObjectOfType<CNCMachineController>();
            if (controller == null)
            {
                Debug.LogError($"'{gameObject.name}' 上的 MachinePartCollider 脚本无法找到场景中的 CNCMachineController！");
                enabled = false;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 检查碰撞的对方是否也是一个机床部件
        MachinePartCollider otherPart = collision.gameObject.GetComponent<MachinePartCollider>();

        if (otherPart != null && controller != null)
        {
            // 如果两个部件都存在，则向主控制器报告碰撞
            Debug.Log($"检测到碰撞: '{this.gameObject.name}' 与 '{otherPart.gameObject.name}'");
            isColliding = true;
            controller.ReportCollision(this, otherPart);
        }
    }

    /// <summary>
    /// 设置碰撞时的高亮颜色
    /// </summary>
    public void SetCollisionColor(Color color)
    {
        if (objectRenderer != null && objectRenderer.material.HasProperty("_Color"))
        {
            objectRenderer.material.color = color;
        }
    }

    /// <summary>
    /// 重置回初始颜色
    /// </summary>
    public void ResetColor()
    {
        if (objectRenderer != null && objectRenderer.material.HasProperty("_Color"))
        {
            isColliding = false;
            objectRenderer.material.color = originalColor;
        }
    }
}
