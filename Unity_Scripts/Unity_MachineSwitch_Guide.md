# Unity机床切换操作指南

## 第一步：创建机床预制体

### 1.1 整理现有机床结构
确保你的现有机床模型按照以下层级结构组织：

```
Machine_5Axis_Current (你的现有机床根节点)
├── Base (基座 - 静止部分)
├── X_Axis (X轴工作台)
│   └── Y_Axis (Y轴工作台)
│       └── Z_Axis (Z轴主轴)
│           └── A_Axis (A轴摆头)
│               └── Tool (刀具)
└── C_Axis (C轴转台)
```

### 1.2 创建第一个机床预制体
1. 在Hierarchy中选中你的机床根节点
2. 将其拖拽到Project窗口的Prefabs文件夹
3. 重命名为 "Machine_5Axis_Standard"
4. 删除场景中的原始机床（我们会通过脚本动态生成）

### 1.3 创建其他机床变体
你需要为每个机床型号创建对应的预制体：
- Machine_3Axis_Vertical (三轴立式机床)
- Machine_5Axis_Horizontal (五轴卧式机床)

**如果没有其他机床模型，可以：**
1. 复制现有预制体
2. 修改其结构（如移除A轴、C轴来模拟三轴机床）
3. 调整外观和尺寸

## 第二步：设置MachineModelManager

### 2.1 创建管理器对象
1. 在场景中创建空的GameObject
2. 命名为 "MachineModelManager"
3. 添加MachineModelManager脚本组件

### 2.2 配置机床生成点
1. 在MachineModelManager下创建子对象
2. 命名为 "MachineSpawnPoint"
3. 设置位置为 (0, 0, 0) 或你希望的机床显示位置
4. 将此对象拖拽到MachineModelManager的Machine Spawn Point字段

### 2.3 配置机床列表
在MachineModelManager组件的Inspector中：

1. 设置Machine Configurations列表大小为3（或你的机床数量）
2. 为每个机床配置以下信息：

**Element 0 - 五轴标准机床：**
- Machine Id: `machine_5axis_standard`
- Machine Name: `五轴标准机床`
- Machine Type: `5-axis`
- Machine Prefab: 拖拽 "Machine_5Axis_Standard" 预制体
- Description: `标准五轴数控机床，适用于复杂曲面加工`

**Element 1 - 三轴立式机床：**
- Machine Id: `machine_3axis_vertical`
- Machine Name: `三轴立式机床`
- Machine Type: `3-axis`
- Machine Prefab: 拖拽对应的三轴机床预制体
- Description: `三轴立式加工中心，适用于通用加工`

**Element 2 - 五轴卧式机床：**
- Machine Id: `machine_5axis_horizontal`
- Machine Name: `五轴卧式机床`
- Machine Type: `5-axis-horizontal`
- Machine Prefab: 拖拽对应的五轴卧式机床预制体
- Description: `五轴卧式加工中心，适用于箱体类零件加工`

## 第三步：配置轴映射

### 3.1 为每个预制体配置轴映射
选中每个机床预制体，在Inspector中展开Axis Mapping：

**对于每个机床，你需要：**
1. 展开预制体（点击预制体名称右侧的箭头）
2. 将对应的Transform组件拖拽到轴映射字段：

```
Axis Mapping配置：
- Base Transform: 拖拽基座对象
- X Axis: 拖拽X轴移动对象
- Y Axis: 拖拽Y轴移动对象  
- Z Axis: 拖拽Z轴移动对象
- A Axis: 拖拽A轴旋转对象
- C Axis: 拖拽C轴旋转对象
- Tool Transform: 拖拽刀具对象
```

### 3.2 设置运动限制
为每个机床配置合理的运动限制：

**五轴机床示例：**
- X Limits: (-500, 500, 100) // 最小值, 最大值, 最大速度
- Y Limits: (-500, 500, 100)
- Z Limits: (-300, 300, 80)
- A Limits: (-180, 180, 45)
- C Limits: (-360, 360, 90)

**三轴机床示例：**
- X Limits: (-400, 400, 100)
- Y Limits: (-400, 400, 100)
- Z Limits: (-200, 200, 80)
- A Limits: (0, 0, 0) // 三轴机床无A轴
- C Limits: (0, 0, 0) // 三轴机床无C轴

## 第四步：更新CNCMachineController

### 4.1 修改现有控制器
1. 找到场景中的CNCMachineController组件
2. 确保它有Base Transform字段（如果没有，重新导入脚本）
3. 清空现有的轴引用（我们会通过MachineModelManager动态设置）

### 4.2 添加MachineModelManager引用
在CNCMachineController的Inspector中：
- 如果有Machine Model Manager字段，将MachineModelManager对象拖拽进去

## 第五步：场景设置

### 5.1 清理场景
1. 删除场景中手动放置的机床模型
2. 保留摄像机、灯光等基础设置
3. 确保MachineModelManager和CNCMachineController都在场景中

### 5.2 测试设置
1. 运行场景
2. 检查Console是否有机床初始化成功的日志
3. 确认第一个机床（默认机床）正确生成

## 第六步：测试切换功能

### 6.1 启动Web服务器
```bash
cd c:\Users\16041\Desktop\项目\PocknetCNC_TWIN
python run_server.py
```

### 6.2 测试Web界面
1. 打开浏览器访问 http://localhost:5000
2. 在左侧面板找到"机床模型选择"
3. 选择不同的机床型号
4. 点击"切换机床"按钮
5. 观察Unity中的机床是否切换

## 常见问题解决

### 问题1：机床切换后没有显示
**解决方案：**
- 检查预制体是否正确拖拽到MachineModelManager
- 确认Machine Spawn Point位置是否正确
- 查看Console错误信息

### 问题2：轴控制不工作
**解决方案：**
- 检查轴映射是否正确配置
- 确认所有必需的轴组件都已分配
- 验证Transform层级结构

### 问题3：Web界面机床列表为空
**解决方案：**
- 确认Python服务器正在运行
- 检查浏览器控制台网络请求
- 验证API接口是否正常响应

## 调试技巧

### Unity调试
```csharp
// 在MachineModelManager中启用调试
[SerializeField] private bool debugMode = true;
```

### Web调试
```javascript
// 浏览器控制台查看
console.log('Available machines:', machines);
```

## 扩展建议

### 添加新机床
1. 创建新的机床预制体
2. 在MachineModelManager中添加新配置
3. 更新后端API的机床列表
4. 测试切换功能

### 自定义机床行为
- 继承MachineConfiguration类添加自定义属性
- 扩展MachineAxisMapping支持特殊轴
- 修改CNCMachineController处理特殊逻辑
