using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(RandomSpawnZone2D))]
public class SpawnZoneEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        SerializedProperty mode = serializedObject.FindProperty("spawnCountMode");
        EditorGUILayout.PropertyField(mode);
        switch ((SpawnCountMode)mode.enumValueIndex)
        {
            case SpawnCountMode.Fixed:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("fixedCount"));
                break;
            case SpawnCountMode.RandomRange:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("randomMinCount"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("randomMaxCount"));
                break;
        }
        SerializedProperty property = serializedObject.GetIterator();
        bool enterChildren = true;
        while (property.NextVisible(enterChildren))
        {
            enterChildren = false;
            string name = property.name;
            if (name == "m_Script" || name == "spawnCountMode" || name == "fixedCount" || name == "randomMinCount" || name == "randomMaxCount" || name == "objectSize") continue;
            EditorGUILayout.PropertyField(property, true);
        }
        serializedObject.ApplyModifiedProperties();
    }
}

