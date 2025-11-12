# 机床轴映射配置快速解决指南

## 问题分析
错误信息：`机床配置 五轴卧式机床 缺少轴映射配置！`

这个错误表示你的机床预制体没有正确配置轴映射。

## 解决方案

### 方案1：给预制体添加MachineConfigurationComponent（推荐）

1. **选中机床预制体**
   ```
   Project窗口 → Prefabs文件夹 → 点击选中你的机床预制体
   ```

2. **添加配置组件**
   ```
   Inspector窗口 → 点击 "Add Component" → 搜索 "MachineConfigurationComponent" → 添加
   ```

3. **配置基本信息**
   ```
   Machine Id: machine_5axis_horizontal
   Machine Name: 五轴卧式机床
   Machine Type: 5-axis-horizontal
   Description: 五轴卧式加工中心
   ```

4. **自动查找轴组件**
   ```
   右键点击 "Machine Configuration Component" 标题
   选择 "自动查找轴组件"
   ```

5. **保存配置**
   ```
   点击预制体右上角的 "Apply" 按钮
   ```

### 方案2：手动配置轴映射

如果自动查找不完整，手动拖拽：

```
展开预制体结构：
- 找到基座对象 → 拖拽到 Base Transform
- 找到X轴对象 → 拖拽到 X Axis  
- 找到Y轴对象 → 拖拽到 Y Axis
- 找到Z轴对象 → 拖拽到 Z Axis
- 找到A轴对象 → 拖拽到 A Axis
- 找到C轴对象 → 拖拽到 C Axis
- 找到刀具对象 → 拖拽到 Tool Transform
```

### 方案3：使用临时机床创建器

如果你还没有其他机床模型：

1. **添加TempMachineCreator脚本**
   ```
   在场景中创建空GameObject → 添加TempMachineCreator脚本
   ```

2. **运行生成临时机床**
   ```
   点击Play按钮 → 脚本会自动创建临时机床
   ```

3. **保存为预制体**
   ```
   停止运行 → 将生成的机床拖拽到Prefabs文件夹
   ```

## 验证配置

配置完成后，运行Unity查看Console：

```
✅ 成功信息：
- "从预制体 XXX 读取配置: XXX"
- "自动配置机床 XXX 轴映射完成"
- "机床配置 XXX 轴映射验证通过"

❌ 错误信息：
- "缺少轴映射配置：Base, X Axis, Y Axis..."
```

## 常见问题

### Q: 找不到对应的Transform名称？
A: 检查你的机床模型内部结构，可能使用不同的命名：
- 基座：Base/Machine_Base/Bed
- X轴：X_Axis/Table_X/XSlide
- Y轴：Y_Axis/Table_Y/YSlide
- Z轴：Z_Axis/Spindle_Z/ZSlide
- A轴：A_Axis/Head_A/ARotate
- C轴：C_Axis/Table_C/CRotate
- 刀具：Tool/Spindle/Cutter

### Q: 三轴机床如何配置？
A: 三轴机床不需要A轴和C轴：
- A Axis和C Axis可以留空
- 或者拖拽到同一个对象（如基座）

### Q: 配置后仍然报错？
A: 确保：
1. 预制体已保存（点击Apply）
2. MachineModelManager中的预制体引用正确
3. 重新运行Unity场景

## 下一步

配置完成后：
1. 运行Unity测试
2. 启动Python服务器
3. 在Web界面测试机床切换
