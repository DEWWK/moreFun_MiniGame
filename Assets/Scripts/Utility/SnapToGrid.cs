using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class SnapChildrenToGrid : MonoBehaviour
{
    // 用于在Inspector中触发操作的标志
    public bool snapNow = false;

    // 运行时检查是否需要执行
    private void Update()
    {
        if (snapNow)
        {
            SnapAllChildren();
            snapNow = false;
        }
    }

    // 执行对齐逻辑
    public void SnapAllChildren()
    {
        foreach (Transform child in transform)
        {
            Vector3 pos = child.position;
            pos.x = Mathf.Round(pos.x);
            pos.z = Mathf.Round(pos.z);
            child.position = pos;
        }

        Debug.Log("子物体 XZ 坐标已对齐至整数");
    }
}

#if UNITY_EDITOR
// 自定义Inspector按钮
[CustomEditor(typeof(SnapChildrenToGrid))]
public class SnapChildrenToGridEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        SnapChildrenToGrid snapper = (SnapChildrenToGrid)target;
        if (GUILayout.Button("一键对齐子物体 XZ 到整数"))
        {
            snapper.SnapAllChildren();
        }
    }
}
#endif