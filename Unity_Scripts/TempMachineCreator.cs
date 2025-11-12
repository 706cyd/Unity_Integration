using UnityEngine;

/// <summary>
/// 临时机床创建器 - 用于快速创建测试机床
/// </summary>
public class TempMachineCreator : MonoBehaviour
{
    [Header("临时机床设置")]
    [SerializeField] private bool createTempMachines = true;
    [SerializeField] private Material axisMaterial;
    
    void Start()
    {
        if (createTempMachines)
        {
            CreateTempMachines();
        }
    }
    
    /// <summary>
    /// 创建临时机床预制体用于测试
    /// </summary>
    void CreateTempMachines()
    {
        // 创建三轴立式机床（简化版）
        Create3AxisMachine();
        
        // 创建五轴卧式机床（简化版）
        Create5AxisHorizontalMachine();
        
        Debug.Log("临时机床预制体已创建，请在Project窗口中将它们保存为预制体");
    }
    
    void Create3AxisMachine()
    {
        GameObject machine = new GameObject("Machine_3Axis_Vertical_Temp");
        
        // 基座
        GameObject baseObj = CreateCube("Base", new Vector3(2, 0.5f, 2), Color.gray);
        baseObj.transform.parent = machine.transform;
        
        // X轴
        GameObject xAxisObj = CreateCube("X_Axis", new Vector3(1.5f, 0.3f, 1.5f), Color.red);
        xAxisObj.transform.parent = baseObj.transform;
        xAxisObj.transform.localPosition = new Vector3(0, 0.4f, 0);
        
        // Y轴
        GameObject yAxisObj = CreateCube("Y_Axis", new Vector3(1f, 0.3f, 1f), Color.green);
        yAxisObj.transform.parent = xAxisObj.transform;
        yAxisObj.transform.localPosition = new Vector3(0, 0.4f, 0);
        
        // Z轴
        GameObject zAxisObj = CreateCube("Z_Axis", new Vector3(0.3f, 2f, 0.3f), Color.blue);
        zAxisObj.transform.parent = yAxisObj.transform;
        zAxisObj.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        // 刀具（简化）
        GameObject toolObj = CreateCube("Tool", new Vector3(0.1f, 0.5f, 0.1f), Color.yellow);
        toolObj.transform.parent = zAxisObj.transform;
        toolObj.transform.localPosition = new Vector3(0, 1.5f, 0);
        
        // 设置位置
        machine.transform.position = new Vector3(-5, 0, 0);
        
        Debug.Log("创建了三轴立式机床临时模型");
    }
    
    void Create5AxisHorizontalMachine()
    {
        GameObject machine = new GameObject("Machine_5Axis_Horizontal_Temp");
        
        // 基座（卧式）
        GameObject baseObj = CreateCube("Base", new Vector3(2, 1.5f, 2), Color.gray);
        baseObj.transform.parent = machine.transform;
        
        // X轴
        GameObject xAxisObj = CreateCube("X_Axis", new Vector3(1.5f, 0.3f, 1.5f), Color.red);
        xAxisObj.transform.parent = baseObj.transform;
        xAxisObj.transform.localPosition = new Vector3(0, 0.8f, 0);
        
        // Y轴
        GameObject yAxisObj = CreateCube("Y_Axis", new Vector3(1f, 0.3f, 1f), Color.green);
        yAxisObj.transform.parent = xAxisObj.transform;
        yAxisObj.transform.localPosition = new Vector3(0, 0.4f, 0);
        
        // Z轴（卧式主轴）
        GameObject zAxisObj = CreateCube("Z_Axis", new Vector3(2f, 0.3f, 0.3f), Color.blue);
        zAxisObj.transform.parent = yAxisObj.transform;
        zAxisObj.transform.localPosition = new Vector3(1f, 0.3f, 0);
        zAxisObj.transform.localRotation = Quaternion.Euler(0, 0, 90);
        
        // A轴（卧式旋转）
        GameObject aAxisObj = CreateCube("A_Axis", new Vector3(0.5f, 0.5f, 0.5f), Color.cyan);
        aAxisObj.transform.parent = zAxisObj.transform;
        aAxisObj.transform.localPosition = new Vector3(1.2f, 0, 0);
        
        // C轴（工作台）
        GameObject cAxisObj = CreateCube("C_Axis", new Vector3(1f, 0.2f, 1f), Color.magenta);
        cAxisObj.transform.parent = baseObj.transform;
        cAxisObj.transform.localPosition = new Vector3(0, -0.5f, 0);
        
        // 刀具
        GameObject toolObj = CreateCube("Tool", new Vector3(0.1f, 0.3f, 0.1f), Color.yellow);
        toolObj.transform.parent = aAxisObj.transform;
        toolObj.transform.localPosition = new Vector3(0.5f, 0, 0);
        
        // 设置位置
        machine.transform.position = new Vector3(5, 0, 0);
        
        Debug.Log("创建了五轴卧式机床临时模型");
    }
    
    GameObject CreateCube(string name, Vector3 scale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.localScale = scale;
        
        Renderer renderer = cube.GetComponent<Renderer>();
        if (axisMaterial != null)
        {
            renderer.material = axisMaterial;
        }
        else
        {
            renderer.material.color = color;
        }
        
        return cube;
    }
}
