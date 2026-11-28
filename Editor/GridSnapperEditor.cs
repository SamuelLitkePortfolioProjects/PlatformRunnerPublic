using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(GridSnapper))]
public class GridSnapperEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GridSnapper snapper = (GridSnapper)target;

        if (GUILayout.Button("Snap Platforms"))
        {
            snapper.SnapAll();
        }
    }
}

