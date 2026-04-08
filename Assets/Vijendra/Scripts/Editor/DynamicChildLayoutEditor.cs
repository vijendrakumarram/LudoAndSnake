using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DynamicChildLayout))]
public class DynamicChildLayoutEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        DynamicChildLayout layout = (DynamicChildLayout)target;

        GUILayout.Space(10);

        if (GUILayout.Button("🔄 Refresh Layout"))
        {
            layout.UpdateLayout();
        }
    }

    void OnSceneGUI()
    {
        DynamicChildLayout layout = (DynamicChildLayout)target;

        if (layout != null)
        {
            layout.UpdateLayout();
        }
    }
}