using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(InkCondition))]
public class InkConditionDrawer : PropertyDrawer
{
    public override float GetPropertyHeight(
        SerializedProperty property,
        GUIContent label
    )
    {
        int lineCount = 4;

        SerializedProperty kind =
            property.FindPropertyRelative("kind");

        if (kind.enumValueIndex == (int)InkCondition.Kind.Number)
        {
            lineCount = 5;
        }

        return (EditorGUIUtility.singleLineHeight +
                EditorGUIUtility.standardVerticalSpacing) *
               lineCount;
    }

    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label
    )
    {
        EditorGUI.BeginProperty(position, label, property);

        SerializedProperty variableName =
            property.FindPropertyRelative("variableName");
        SerializedProperty kind =
            property.FindPropertyRelative("kind");
        SerializedProperty expectedBoolValue =
            property.FindPropertyRelative("expectedBoolValue");
        SerializedProperty comparison =
            property.FindPropertyRelative("comparison");
        SerializedProperty targetNumber =
            property.FindPropertyRelative("targetNumber");

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;
        Rect line = new Rect(
            position.x,
            position.y,
            position.width,
            lineHeight
        );

        string header = label.text;
        if (header.StartsWith("Element "))
        {
            header = "Condition " + header.Substring("Element ".Length);
        }

        EditorGUI.LabelField(line, header, EditorStyles.boldLabel);
        line.y += lineHeight + spacing;

        EditorGUI.PropertyField(
            line,
            variableName,
            new GUIContent("Variable Name")
        );
        line.y += lineHeight + spacing;

        EditorGUI.PropertyField(
            line,
            kind,
            new GUIContent("Kind")
        );
        line.y += lineHeight + spacing;

        if (kind.enumValueIndex == (int)InkCondition.Kind.Number)
        {
            EditorGUI.PropertyField(
                line,
                comparison,
                new GUIContent("Comparison")
            );
            line.y += lineHeight + spacing;

            EditorGUI.PropertyField(
                line,
                targetNumber,
                new GUIContent("Target Number")
            );
        }
        else
        {
            EditorGUI.PropertyField(
                line,
                expectedBoolValue,
                new GUIContent("Expected Bool Value")
            );
        }

        EditorGUI.EndProperty();
    }
}
