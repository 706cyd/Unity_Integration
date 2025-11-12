using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 机床模型配置数据结构
/// </summary>
[System.Serializable]
public class MachineConfiguration
{
    public string machineId;           // 机床唯一标识
    public string machineName;         // 机床显示名称
    public string machineType;         // 机床类型 (五轴、三轴等)
    public GameObject machinePrefab;   // 机床预制体
    public string description;         // 机床描述
    
    // 轴映射和限制将从预制体的MachineConfigurationComponent自动读取
    [System.NonSerialized]
    public MachineAxisMapping axisMapping;
    [System.NonSerialized]
    public MachineLimits limits;
}

/// <summary>
/// 机床运动限制
/// </summary>
[System.Serializable]
public class MachineLimits
{
    public Vector3 xLimits = new Vector3(-500, 500, 0);  // X轴最小、最大、速度限制
    public Vector3 yLimits = new Vector3(-500, 500, 0);  // Y轴最小、最大、速度限制
    public Vector3 zLimits = new Vector3(-300, 300, 0);  // Z轴最小、最大、速度限制
    public Vector3 aLimits = new Vector3(-180, 180, 0);  // A轴最小、最大、速度限制
    public Vector3 cLimits = new Vector3(-360, 360, 0);  // C轴最小、最大、速度限制
}

/// <summary>
/// 机床模型管理器
/// </summary>
public class MachineModelManager : MonoBehaviour
{
    [Header("机床配置")]
    [SerializeField] private List<MachineConfiguration> machineConfigurations = new List<MachineConfiguration>();
    [SerializeField] private Transform machineSpawnPoint; // 机床生成点
    [SerializeField] private string defaultMachineId = "machine_5axis_standard";
    [SerializeField] private bool debugMode = true;
    
    [Header("实例管理")]
    [SerializeField] private string currentMachineId = "";
    [SerializeField] private GameObject currentMachineInstance; // 当前机床实例
    
    private Dictionary<string, MachineConfiguration> machineConfigDict = new Dictionary<string, MachineConfiguration>();
    
    void Start()
    {
        InitializeMachineList();
        
        // 如果没有指定当前机床，使用第一个可用的机床
        if (string.IsNullOrEmpty(currentMachineId) && machineConfigurations.Count > 0)
        {
            currentMachineId = machineConfigurations[0].machineId;
            SwitchToMachine(currentMachineId);
        }
    }
    
    /// <summary>
    /// 初始化机床列表
    /// </summary>
    private void InitializeMachineList()
    {
        // 如果没有配置机床，使用默认配置
        if (machineConfigurations == null || machineConfigurations.Count == 0)
        {
            CreateDefaultConfigurations();
        }
        
        // 从预制体读取配置
        for (int i = 0; i < machineConfigurations.Count; i++)
        {
            var config = machineConfigurations[i];
            
            if (config.machinePrefab == null)
            {
                Debug.LogError($"机床配置 {config.machineName} 缺少预制体引用！");
                continue;
            }
            
            // 从预制体的MachineConfigurationComponent读取配置
            var configComponent = config.machinePrefab.GetComponent<MachineConfigurationComponent>();
            if (configComponent != null)
            {
                var prefabConfig = configComponent.GetConfiguration();
                
                // 更新当前配置
                config.machineId = prefabConfig.machineId;
                config.machineName = prefabConfig.machineName;
                config.machineType = prefabConfig.machineType;
                config.description = prefabConfig.description;
                config.axisMapping = prefabConfig.axisMapping;
                config.limits = prefabConfig.limits;
                
                if (debugMode)
                {
                    Debug.Log($"从预制体 {config.machinePrefab.name} 读取配置: {prefabConfig.machineName}");
                }
            }
            else
            {
                Debug.LogError($"预制体 {config.machinePrefab.name} 缺少MachineConfigurationComponent组件！");
                continue;
            }
            
            // 验证配置完整性
            var missingAxes = new List<string>();
            if (config.axisMapping == null)
            {
                Debug.LogError($"机床配置 {config.machineName} 轴映射为空！");
                continue;
            }
            
            // 检查必需的轴组件（Tool现在是可选的）
            if (config.axisMapping.baseTransform == null) missingAxes.Add("Base");
            if (config.axisMapping.xAxis == null) missingAxes.Add("X Axis");
            if (config.axisMapping.yAxis == null) missingAxes.Add("Y Axis");
            if (config.axisMapping.zAxis == null) missingAxes.Add("Z Axis");
            // Tool现在是可选的，不检查
            // A轴和C轴对于某些机床类型也是可选的
            
            if (missingAxes.Count > 0)
            {
                Debug.LogError($"机床配置 {config.machineName} 缺少轴映射配置：{string.Join(", ", missingAxes)}");
                Debug.LogWarning($"请为预制体 {config.machinePrefab.name} 的MachineConfigurationComponent配置轴映射！");
            }
            else
            {
                // 检查可选组件
                var optionalComponents = new List<string>();
                if (config.axisMapping.toolTransform == null) optionalComponents.Add("Tool");
                if (config.axisMapping.aAxis == null) optionalComponents.Add("A Axis");
                if (config.axisMapping.cAxis == null) optionalComponents.Add("C Axis");
                
                if (debugMode)
                {
                    Debug.Log($"机床配置 {config.machineName} 轴映射验证通过");
                    if (optionalComponents.Count > 0)
                    {
                        Debug.Log($"可选组件未配置（可忽略）：{string.Join(", ", optionalComponents)}");
                    }
                }
            }
        }
        
        if (debugMode)
        {
            Debug.Log($"机床列表初始化完成，共 {machineConfigurations.Count} 个机床配置");
        }
        
        InitializeMachineConfigurations();
    }
    
    /// <summary>
    /// 创建默认机床配置
    /// </summary>
    private void CreateDefaultConfigurations()
    {
        machineConfigurations = new List<MachineConfiguration>();
        
        // 创建默认五轴机床配置（只需要基本信息，轴映射从预制体读取）
        var default5Axis = new MachineConfiguration
        {
            machineId = "machine_5axis_standard",
            machineName = "五轴标准机床",
            machineType = "5-axis",
            description = "标准五轴数控机床，适用于复杂曲面加工",
            machinePrefab = null, // 需要在Inspector中手动指定
            axisMapping = null,   // 将从预制体读取
            limits = null         // 将从预制体读取
        };
        
        machineConfigurations.Add(default5Axis);
        
        if (debugMode)
        {
            Debug.Log("创建了默认机床配置（需要在Inspector中指定预制体）");
        }
    }
    
    /// <summary>
    /// 初始化机床配置字典
    /// </summary>
    private void InitializeMachineConfigurations()
    {
        machineConfigDict.Clear();
        foreach (var config in machineConfigurations)
        {
            if (!string.IsNullOrEmpty(config.machineId))
            {
                machineConfigDict[config.machineId] = config;
            }
        }
    }
    
    /// <summary>
    /// 自动配置机床轴映射
    /// </summary>
    /// <param name="config">机床配置</param>
    private void AutoConfigureMachineAxis(MachineConfiguration config)
    {
        if (config.machinePrefab == null) return;
        
        // 尝试从预制体的MachineConfigurationComponent获取配置
        var configComponent = config.machinePrefab.GetComponent<MachineConfigurationComponent>();
        if (configComponent != null)
        {
            // 调用自动查找功能
            configComponent.AutoFindAxisComponents();
            var updatedConfig = configComponent.GetConfiguration();
            
            // 更新配置
            config.axisMapping = updatedConfig.axisMapping;
            
            if (debugMode)
            {
                Debug.Log($"自动配置机床 {config.machineName} 轴映射完成");
            }
            return;
        }
        
        // 如果没有配置组件，手动查找
        if (config.axisMapping == null)
        {
            config.axisMapping = new MachineAxisMapping();
        }
        
        // 查找轴组件
        Transform[] transforms = config.machinePrefab.GetComponentsInChildren<Transform>(true);
        foreach (Transform t in transforms)
        {
            switch (t.name.ToLower())
            {
                case "base":
                case "machine_base":
                case "bed":
                    if (config.axisMapping.baseTransform == null)
                        config.axisMapping.baseTransform = t;
                    break;
                case "x_axis":
                case "table_x":
                case "xslide":
                    if (config.axisMapping.xAxis == null)
                        config.axisMapping.xAxis = t;
                    break;
                case "y_axis":
                case "table_y":
                case "yslide":
                    if (config.axisMapping.yAxis == null)
                        config.axisMapping.yAxis = t;
                    break;
                case "z_axis":
                case "spindle_z":
                case "zslide":
                    if (config.axisMapping.zAxis == null)
                        config.axisMapping.zAxis = t;
                    break;
                case "a_axis":
                case "head_a":
                case "arotate":
                    if (config.axisMapping.aAxis == null)
                        config.axisMapping.aAxis = t;
                    break;
                case "c_axis":
                case "table_c":
                case "crotate":
                    if (config.axisMapping.cAxis == null)
                        config.axisMapping.cAxis = t;
                    break;
                case "tool":
                case "spindle":
                case "cutter":
                    if (config.axisMapping.toolTransform == null)
                        config.axisMapping.toolTransform = t;
                    break;
            }
        }
        
        if (debugMode)
        {
            Debug.Log($"手动配置机床 {config.machineName} 轴映射完成");
        }
    }
    
    /// <summary>
    /// 切换到指定机床
    /// </summary>
    /// <param name="machineId">机床ID</param>
    /// <returns>切换是否成功</returns>
    public bool SwitchToMachine(string machineId)
    {
        if (!machineConfigDict.ContainsKey(machineId))
        {
            Debug.LogError($"机床ID {machineId} 不存在！");
            return false;
        }
        
        var config = machineConfigDict[machineId];
        
        // 销毁当前机床实例
        if (currentMachineInstance != null)
        {
            DestroyImmediate(currentMachineInstance);
        }
        
        // 实例化新的机床
        if (config.machinePrefab != null)
        {
            currentMachineInstance = Instantiate(config.machinePrefab, machineSpawnPoint);
            currentMachineInstance.name = $"Machine_{config.machineId}";
            
            // 更新轴映射
            UpdateAxisMapping(config.axisMapping);
            
            currentMachineId = machineId;
            
            Debug.Log($"成功切换到机床: {config.machineName} (ID: {machineId})");
            return true;
        }
        else
        {
            Debug.LogError($"机床 {config.machineName} 的预制体为空！");
            return false;
        }
    }
    
    /// <summary>
    /// 更新轴映射引用
    /// </summary>
    /// <param name="mapping">新的轴映射</param>
    private void UpdateAxisMapping(MachineAxisMapping mapping)
    {
        // 这里需要更新CNCMachineController中的轴引用
        var controller = FindFirstObjectByType<CNCMachineController>();
        if (controller != null)
        {
            controller.UpdateMachineComponents(mapping);
        }
    }
    
    /// <summary>
    /// 获取当前机床配置
    /// </summary>
    /// <returns>当前机床配置</returns>
    public MachineConfiguration GetCurrentMachineConfiguration()
    {
        if (!string.IsNullOrEmpty(currentMachineId) && machineConfigDict.ContainsKey(currentMachineId))
        {
            return machineConfigDict[currentMachineId];
        }
        return null;
    }
    
    /// <summary>
    /// 获取所有可用机床配置
    /// </summary>
    /// <returns>机床配置列表</returns>
    public List<MachineConfiguration> GetAllMachineConfigurations()
    {
        return machineConfigurations;
    }
    
    /// <summary>
    /// 添加新的机床配置
    /// </summary>
    /// <param name="config">机床配置</param>
    public void AddMachineConfiguration(MachineConfiguration config)
    {
        if (!string.IsNullOrEmpty(config.machineId))
        {
            machineConfigurations.Add(config);
            machineConfigDict[config.machineId] = config;
        }
    }
    
    /// <summary>
    /// 获取当前轴映射
    /// </summary>
    /// <returns>当前轴映射</returns>
    public MachineAxisMapping GetCurrentAxisMapping()
    {
        var currentConfig = GetCurrentMachineConfiguration();
        return currentConfig?.axisMapping;
    }
}
