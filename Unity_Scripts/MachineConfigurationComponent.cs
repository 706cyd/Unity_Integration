using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 机床配置组件 - 挂载到机床预制体上
/// 用于在Inspector中配置轴映射
/// </summary>
public class MachineConfigurationComponent : MonoBehaviour
{
    [Header("机床基本信息")]
    [SerializeField] private string machineId;
    [SerializeField] private string machineName;
    [SerializeField] private string machineType;
    [SerializeField] private string description;
    
    [Header("轴映射配置")]
    [SerializeField] private Transform baseTransform;
    [SerializeField] private Transform xAxis;
    [SerializeField] private Transform yAxis;
    [SerializeField] private Transform zAxis;
    [SerializeField] private Transform aAxis;
    [SerializeField] private Transform cAxis;
    [SerializeField] private Transform toolTransform;
    
    [Header("运动限制")]
    [SerializeField] private Vector3 xLimits = new Vector3(-500, 500, 100);
    [SerializeField] private Vector3 yLimits = new Vector3(-500, 500, 100);
    [SerializeField] private Vector3 zLimits = new Vector3(-300, 300, 80);
    [SerializeField] private Vector3 aLimits = new Vector3(-180, 180, 45);
    [SerializeField] private Vector3 cLimits = new Vector3(-360, 360, 90);
    
    /// <summary>
    /// 获取机床配置
    /// </summary>
    /// <returns>机床配置对象</returns>
    public MachineConfiguration GetConfiguration()
    {
        var config = new MachineConfiguration
        {
            machineId = this.machineId,
            machineName = this.machineName,
            machineType = this.machineType,
            machinePrefab = this.gameObject,
            description = this.description,
            axisMapping = new MachineAxisMapping
            {
                baseTransform = this.baseTransform,
                xAxis = this.xAxis,
                yAxis = this.yAxis,
                zAxis = this.zAxis,
                aAxis = this.aAxis,
                cAxis = this.cAxis,
                toolTransform = this.toolTransform
            },
            limits = new MachineLimits
            {
                xLimits = this.xLimits,
                yLimits = this.yLimits,
                zLimits = this.zLimits,
                aLimits = this.aLimits,
                cLimits = this.cLimits
            }
        };
        
        return config;
    }
    
    /// <summary>
    /// 验证配置完整性
    /// </summary>
    /// <returns>配置是否有效</returns>
    public bool ValidateConfiguration()
    {
        if (string.IsNullOrEmpty(machineId))
        {
            Debug.LogError($"机床 {gameObject.name} 缺少ID配置");
            return false;
        }
        
        // 检查必需的轴组件（Tool现在是可选的）
        if (baseTransform == null || xAxis == null || yAxis == null || zAxis == null)
        {
            Debug.LogError($"机床 {machineId} 缺少必需的轴组件引用");
            return false;
        }
        
        // 检查可选组件，但不影响验证结果
        var missingOptional = new List<string>();
        if (toolTransform == null) missingOptional.Add("Tool");
        if (aAxis == null) missingOptional.Add("A Axis");
        if (cAxis == null) missingOptional.Add("C Axis");
        
        if (missingOptional.Count > 0)
        {
            Debug.LogWarning($"机床 {machineId} 可选组件未配置（可忽略）：{string.Join(", ", missingOptional)}");
        }
        
        return true;
    }
    
    /// <summary>
    /// 自动查找轴组件（基于命名规范）
    /// </summary>
    [ContextMenu("自动查找轴组件")]
    public void AutoFindAxisComponents()
    {
        // 查找基座
        baseTransform = FindTransformRecursive("Base") ?? 
                        FindTransformRecursive("Machine_Base") ?? 
                        FindTransformRecursive("Bed") ??
                        transform;
        
        // 查找各轴
        xAxis = FindTransformRecursive("X_Axis") ?? 
                FindTransformRecursive("Table_X") ?? 
                FindTransformRecursive("XSlide");
        
        yAxis = FindTransformRecursive("Y_Axis") ?? 
                FindTransformRecursive("Table_Y") ?? 
                FindTransformRecursive("YSlide");
        
        zAxis = FindTransformRecursive("Z_Axis") ?? 
                FindTransformRecursive("Spindle_Z") ?? 
                FindTransformRecursive("ZSlide");
        
        aAxis = FindTransformRecursive("A_Axis") ?? 
                FindTransformRecursive("Head_A") ?? 
                FindTransformRecursive("ARotate");
        
        cAxis = FindTransformRecursive("C_Axis") ?? 
                FindTransformRecursive("Table_C") ?? 
                FindTransformRecursive("CRotate");
        
        toolTransform = FindTransformRecursive("Tool") ?? 
                        FindTransformRecursive("Spindle") ?? 
                        FindTransformRecursive("Cutter");
        
        Debug.Log($"自动查找完成 - 找到组件：Base={baseTransform != null}, X={xAxis != null}, Y={yAxis != null}, Z={zAxis != null}, A={aAxis != null}, C={cAxis != null}, Tool={toolTransform != null}");
    }
    
    /// <summary>
    /// 递归查找Transform组件
    /// </summary>
    /// <param name="name">组件名称</param>
    /// <returns>找到的Transform组件</returns>
    private Transform FindTransformRecursive(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        
        Transform[] transforms = GetComponentsInChildren<Transform>(true);
        foreach (Transform t in transforms)
        {
            if (t.name == name)
            {
                return t;
            }
        }
        return null;
    }
    
    void OnValidate()
    {
        // 确保限制值的合理性
        xLimits.y = Mathf.Max(xLimits.x, xLimits.y);
        yLimits.y = Mathf.Max(yLimits.x, yLimits.y);
        zLimits.y = Mathf.Max(zLimits.x, zLimits.y);
        aLimits.y = Mathf.Max(aLimits.x, aLimits.y);
        cLimits.y = Mathf.Max(cLimits.x, cLimits.y);
        
        // 确保速度值为正数
        xLimits.z = Mathf.Max(0, xLimits.z);
        yLimits.z = Mathf.Max(0, yLimits.z);
        zLimits.z = Mathf.Max(0, zLimits.z);
        aLimits.z = Mathf.Max(0, aLimits.z);
        cLimits.z = Mathf.Max(0, cLimits.z);
    }
}
