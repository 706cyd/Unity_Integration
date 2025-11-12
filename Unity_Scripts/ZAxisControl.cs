using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZAxisControl : MonoBehaviour
{
    // 当启用自动控制时，若场景中存在同一对象上的CNCMachineController，它可能在每帧覆盖位姿，导致看不到运动。
    // 这里在启用自动控制时临时禁用该控制器，在禁用自动控制时恢复。
    private MonoBehaviour cncMachineController; // 通过类型名匹配，避免显式依赖
    private bool? cncPrevEnabled;               // 记录原始启用状态以便恢复

    [Header("控制选项")]
    [Tooltip("是否启用Z轴自动控制。如果禁用，将不会干扰CNCMachineController的控制。")]
    public bool enableAutoControl = false;  // 默认禁用，避免与CNCMachineController冲突
    
    [Header("运动参数")]
    public Vector3 startPos = new Vector3(0.0f, 0.2f, -0.15f);  // 初始位置
    public Vector3 endPos = new Vector3(0.0f, 0.2f, 0.15f);      // 目标位置
    public float moveSpeed = 0.03f;  // 固定移动速度（单位：每秒）

    [Header("波形参数")]
    public float waveAmplitude = 10f; // 正弦波幅度(单位：毫米)
    public float waveFrequency = 2f; // 正弦波频率(每秒周期数)

    private float journeyLength;  // 初始位置到目标位置的距离
    private float startTime;      // 开始时间
    
    // Start is called before the first frame update
    void Start()
    {
        // 尝试找到同一物体上的CNCMachineController（按类型名匹配）
        TryCacheCncController();

        // 如果禁用了自动控制，直接返回
        if (!enableAutoControl)
        {
            Debug.Log("ZAxisControl: 自动控制已禁用，不会干扰CNCMachineController");
            return;
        }
        
        // 设置初始位置
        transform.position = startPos;

        // 计算从初始位置到目标位置的总距离
        journeyLength = Vector3.Distance(startPos, endPos);

        // 记录开始时间
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        // 如果禁用了自动控制，不执行任何操作
        if (!enableAutoControl)
        {
            return;
        }
        
        // 计算从开始到当前时间已经经过的时间
        float distanceCovered = (Time.time - startTime) * moveSpeed;

        float t = Mathf.Clamp01(distanceCovered / journeyLength);

        // 直线插值计算位置
        Vector3 pos = Vector3.Lerp(startPos, endPos, t);

        // 在X方向添加正弦波，使轨迹呈现波浪形
        pos.x += Mathf.Sin(t * Mathf.PI * waveFrequency) * waveAmplitude;

        transform.position = pos;
    }
    
    /// <summary>
    /// 启用自动控制（供外部调用）
    /// </summary>
    public void EnableAutoControl()
    {
        // 临时禁用CNCMachineController，避免位置被覆盖
        SetCncControllerEnabled(false);

        enableAutoControl = true;
        startTime = Time.time;
        transform.position = startPos;
        journeyLength = Vector3.Distance(startPos, endPos);
        Debug.Log("ZAxisControl: 自动控制已启用");
    }
    
    /// <summary>
    /// 禁用自动控制（供外部调用）
    /// </summary>
    public void DisableAutoControl()
    {
        enableAutoControl = false;

        // 恢复CNCMachineController原状态
        SetCncControllerEnabled(true);

        Debug.Log("ZAxisControl: 自动控制已禁用");
    }

    private void TryCacheCncController()
    {
        // 仅在未缓存时查找
        if (cncMachineController != null) return;

        var behaviours = GetComponents<MonoBehaviour>();
        foreach (var b in behaviours)
        {
            if (b == null) continue;
            var typeName = b.GetType().Name;
            if (typeName == "CNCMachineController")
            {
                cncMachineController = b;
                cncPrevEnabled = b.enabled;
                Debug.Log("ZAxisControl: 已检测到 CNCMachineController，自动控制时将临时禁用该组件。");
                break;
            }
        }
    }

    private void SetCncControllerEnabled(bool restoreOrEnable)
    {
        TryCacheCncController();
        if (cncMachineController == null) return;

        if (restoreOrEnable)
        {
            // 恢复到先前状态（若记录过），否则启用
            if (cncPrevEnabled.HasValue)
            {
                cncMachineController.enabled = cncPrevEnabled.Value;
            }
            else
            {
                cncMachineController.enabled = true;
            }
        }
        else
        {
            // 记录原始状态并禁用
            cncPrevEnabled = cncMachineController.enabled;
            cncMachineController.enabled = false;
        }
    }
}
