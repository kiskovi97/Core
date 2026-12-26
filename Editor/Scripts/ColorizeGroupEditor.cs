using UnityEditor;
using UnityEngine;

namespace Kiskovi.Core
{
    [CustomEditor(typeof(ColorizeGroup), editorForChildClasses: true)]
    internal class ColorizeGroupEditor : Editor
    {
        ColorizeGroup colorizeGroup;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            colorizeGroup = (ColorizeGroup)target;

            if (colorizeGroup == null)
                return;

            EditorGUILayout.Space();
            if (GUILayout.Button("Test OnEnable"))
            {
                colorizeGroup.OnEnable();
            }
        }
    }
}
