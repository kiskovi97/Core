using UnityEditor;
using UnityEngine;

namespace Kiskovi.Core
{
    [CustomEditor(typeof(Colorize), editorForChildClasses: true)]
    internal class ColorizeEditor : Editor
    {
        Colorize colorize;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            colorize = (Colorize)target;

            if (colorize == null)
                return;

            EditorGUILayout.Space();
            if (GUILayout.Button("Test OnEnable"))
            {
                colorize.OnEnable();
            }
        }
    }
}
