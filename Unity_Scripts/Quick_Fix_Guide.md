# 机床配置问题解决方案

## 问题原因
MachineModelManager中的Axis Mapping字段只能在Scene中选择物体，无法从预制体中选择。现在已修复此问题。

## 新的配置流程

### 第一步：给机床预制体添加配置组件

1. **选中机床预制体**
   ```
   Project窗口 → Prefabs → 点击你的机床预制体
   ```

2. **添加MachineConfigurationComponent**
   ```
   Inspector → Add Component → 搜索 "MachineConfigurationComponent" → 添加
   ```

3. **配置基本信息**
   ```
   Machine Id: machine_5axis_standard
   Machine Name: 五轴标准机床
   Machine Type: 5-axis
   Description: 标准五轴数控机床
   ```

4. **配置轴映射**
   ```
   展开预制体（点击预制体名称旁的箭头）
   拖拽对应的Transform到轴映射字段：
   - Base → Base Transform
   - X_Axis → X Axis
   - Y_Axis → Y Axis
   - Z_Axis → Z Axis
   - A_Axis → A Axis
   - C_Axis → C Axis
   - Tool → Tool Transform
   ```

5. **保存预制体**
   ```
   点击预制体右上角的 "Apply" 按钮
   ```

### 第二步：简化MachineModelManager配置

现在MachineModelManager只需要指定预制体：

```
MachineModelManager Inspector配置：
├─ Machine Configurations
│  ├─ Size: 1
│  └─ Element 0
│     ├─ Machine Id: machine_5axis_standard
│     ├─ Machine Name: 五轴标准机床
│     ├─ Machine Type: 5-axis
│     ├─ Machine Prefab: [拖拽机床预制体]
│     └─ Description: 标准五轴数控机床
```

**注意：Axis Mapping和Limits字段已移除，所有配置从预制体读取！**

### 第三步：验证配置

运行Unity查看Console：

```
✅ 成功信息：
"从预制体 Machine_5Axis_Standard 读取配置: 五轴标准机床"
"机床配置 五轴标准机床 轴映射验证通过"

❌ 错误信息：
"预制体 XXX 缺少MachineConfigurationComponent组件！"
"机床配置 XXX 缺少轴映射配置：Base, X Axis, Y Axis..."
```

## 快速修复步骤

### 如果仍然报错"缺少轴映射配置"：

1. **检查预制体是否有MachineConfigurationComponent**
   ```
   选中预制体 → 查看Inspector → 确认有MachineConfigurationComponent组件
   ```

2. **检查轴映射是否已配置**
   ```
   展开Axis Mapping → 确认所有字段都有Transform引用
   ```

3. **使用自动查找功能**
   ```
   右键点击MachineConfigurationComponent → "自动查找轴组件"
   ```

4. **保存预制体**
   ```
   点击预制体的"Apply"按钮
   ```

5. **重新运行Unity**
   ```
   停止运行 → 重新点击Play
   ```

## 优势

新的配置方式：
- ✅ 只需在预制体上配置一次
- ✅ 轴映射从预制体自动读取
- ✅ 配置更清晰，便于管理
- ✅ 避免Scene中选择预制体组件的限制

## 多个机床配置

对于多个机床，重复相同步骤：

```
1. 为每个机床预制体添加MachineConfigurationComponent
2. 配置各自的轴映射
3. 在MachineModelManager中添加多个配置项
4. 每个配置项只指定预制体即可
```
