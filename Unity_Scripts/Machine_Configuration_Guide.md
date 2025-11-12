# 机床模型配置指南

## 概述

本系统支持在Web界面中动态切换不同的机床模型，同时保持控制脚本的兼容性。机床切换系统基于以下核心组件：

1. **MachineModelManager** - Unity中的机床模型管理器
2. **CNCMachineController** - 增强的机床控制器，支持动态组件更新
3. **Web界面** - 提供机床选择和切换功能
4. **WebSocket通信** - 实时传输切换指令

## 机床结构要求

所有机床模型必须遵循统一的轴结构命名规范：

### 必需的组件
- **baseTransform** - 机床基座（静止部分）
- **xAxis** - X轴移动工作台
- **yAxis** - Y轴移动工作台  
- **zAxis** - Z轴主轴/立柱
- **aAxis** - A轴旋转摆头
- **cAxis** - C轴旋转工作台
- **toolTransform** - 刀具组件

### 组件层级结构
```
Machine_Base (baseTransform)
├── X_Axis (xAxis)
│   └── Y_Axis (yAxis)
│       └── Z_Axis (zAxis)
│           └── A_Axis (aAxis)
│               └── Tool (toolTransform)
└── C_Axis (cAxis) [独立于X/Y/Z轴链]
```

## 配置步骤

### 1. 创建机床预制体

1. 在Unity中创建新的机床模型
2. 按照上述结构命名和组织Transform组件
3. 确保所有轴组件都有正确的Transform层级关系
4. 将机床保存为预制体(Prefab)

### 2. 配置MachineModelManager

```csharp
// 在Inspector中配置机床列表
public class MachineModelManager : MonoBehaviour
{
    [SerializeField] private List<MachineConfiguration> machineConfigurations;
    
    // 示例配置：
    // - machine_5axis_standard: 标准五轴机床
    // - machine_3axis_vertical: 三轴立式机床  
    // - machine_5axis_horizontal: 五轴卧式机床
}
```

### 3. 设置轴映射

为每个机床配置轴映射：

```csharp
var config = new MachineConfiguration
{
    machineId = "machine_5axis_standard",
    machineName = "五轴标准机床",
    machinePrefab = fiveAxisPrefab,
    axisMapping = new MachineAxisMapping
    {
        baseTransform = baseTransform,
        xAxis = xAxisTransform,
        yAxis = yAxisTransform,
        zAxis = zAxisTransform,
        aAxis = aAxisTransform,
        cAxis = cAxisTransform,
        toolTransform = toolTransform
    }
};
```

## Web API接口

### 获取可用机床列表
```http
GET /api/machines
```

响应：
```json
{
    "success": true,
    "machines": [
        {
            "id": "machine_5axis_standard",
            "name": "五轴标准机床",
            "type": "5-axis",
            "description": "标准五轴数控机床"
        }
    ]
}
```

### 切换机床
```http
POST /api/machines/switch
Content-Type: application/json

{
    "machine_id": "machine_5axis_standard"
}
```

## WebSocket通信协议

### 切换指令格式
```json
{
    "type": "switch_machine",
    "machine_id": "machine_5axis_standard"
}
```

### Unity接收处理
```csharp
public void ReceiveTransformData(string jsonData)
{
    var data = JsonConvert.DeserializeObject<UnityTransformData>(jsonData);
    
    if (data.transforms.ContainsKey("switch_machine"))
    {
        HandleMachineSwitch(data.transforms["switch_machine"]);
    }
}
```

## 兼容性保证

### 控制脚本兼容性
- 所有机床使用相同的控制接口(`CNCMachineController`)
- 轴名称标准化：X, Y, Z, A, C
- 运动数据格式保持一致

### 数据格式统一
```json
{
    "timestamp": 1234567890.0,
    "transforms": {
        "table_x": {"position": {"x": 100.0, "y": 0.0, "z": 0.0}},
        "table_y": {"position": {"x": 0.0, "y": 50.0, "z": 0.0}},
        "spindle_z": {"position": {"x": 0.0, "y": 0.0, "z": -25.0}},
        "head_a": {"rotation": {"x": 10.5, "y": 0.0, "z": 0.0}},
        "table_c": {"rotation": {"x": 0.0, "y": 0.0, "z": -30.0}}
    }
}
```

## 故障排除

### 常见问题

1. **机床切换后无响应**
   - 检查轴映射是否正确配置
   - 验证所有必需的Transform组件是否存在
   - 查看Unity Console错误信息

2. **Web界面机床列表为空**
   - 确认后端API `/api/machines` 正常响应
   - 检查网络连接和跨域设置

3. **控制指令失效**
   - 确认`CNCMachineController`组件已正确更新轴引用
   - 检查WebSocket连接状态

### 调试方法

1. **Unity调试**
   ```csharp
   [SerializeField] private bool debugMode = true;
   // 启用详细日志输出
   ```

2. **Web调试**
   ```javascript
   // 浏览器控制台查看网络请求
   console.log('Machine switch response:', data);
   ```

## 扩展指南

### 添加新机床类型

1. 创建新的机床预制体
2. 在`MachineModelManager`中添加配置
3. 更新后端API机床列表
4. 测试切换功能和控制兼容性

### 自定义轴配置
对于特殊机床结构，可以扩展`MachineAxisMapping`类：

```csharp
[System.Serializable]
public class CustomMachineAxisMapping : MachineAxisMapping
{
    public Transform bAxis;  // 添加B轴支持
    public Transform uAxis;  // 添加U轴支持
}
```

## 性能优化

1. **预制体缓存** - 预加载所有机床预制体
2. **异步切换** - 使用协程处理大型模型加载
3. **内存管理** - 及时销毁未使用的机床实例
4. **LOD支持** - 为复杂机床添加细节级别控制
