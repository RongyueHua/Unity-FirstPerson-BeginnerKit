using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DialogueTrigger))]
public class DialogueTriggerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        // ---------- 基础设置 ----------
        EditorGUILayout.LabelField(
            "Basic Settings",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("dialogueManager")
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("dialogueLookTarget")
        );

        EditorGUILayout.Space();


        // ---------- 触发方式 ----------
        EditorGUILayout.LabelField(
            "Trigger Settings",
            EditorStyles.boldLabel
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("triggerMode")
        );

        EditorGUILayout.PropertyField(
            serializedObject.FindProperty("repeatable")
        );

        SerializedProperty repeatable =
            serializedObject.FindProperty("repeatable");

        if (!repeatable.boolValue)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty("triggerID")
            );
        }

        EditorGUILayout.Space();


        // ---------- Dialogue 类型 ----------

        EditorGUILayout.LabelField(
            "Dialogue Logic",
            EditorStyles.boldLabel
        );

        SerializedProperty logicType =
            serializedObject.FindProperty("logicType");

        EditorGUILayout.PropertyField(
            logicType,
            new GUIContent("Logic Type")
        );

        DialogueTrigger.DialogueLogicType selectedType =
            (DialogueTrigger.DialogueLogicType)
            logicType.enumValueIndex;


        // =====================================
        // None
        // =====================================

        if (selectedType ==
            DialogueTrigger.DialogueLogicType.None)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty("knotName"),
                new GUIContent("Knot Name")
            );
        }


        // =====================================
        // Bool Condition
        // =====================================

        else if (selectedType ==
                 DialogueTrigger.DialogueLogicType.BoolCondition)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "inkConditionVariable"
                ),
                new GUIContent("Ink Variable")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "expectedBoolValue"
                ),
                new GUIContent("Expected Value")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty("knotName"),
                new GUIContent("Knot Name")
            );
        }


        // =====================================
        // Bool Branch
        // =====================================

        else if (selectedType ==
                 DialogueTrigger.DialogueLogicType.BoolBranch)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "inkConditionVariable"
                ),
                new GUIContent("Ink Variable")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "trueKnotName"
                ),
                new GUIContent("True Knot")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "falseKnotName"
                ),
                new GUIContent("False Knot")
            );
        }


        // =====================================
        // Number Condition
        // =====================================

        else if (selectedType ==
         DialogueTrigger.DialogueLogicType.NumberCondition)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "inkConditionVariable"
                ),
                new GUIContent("Ink Variable")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "numberComparison"
                ),
                new GUIContent("Comparison")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "targetNumber"
                ),
                new GUIContent("Target Number")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "knotName"
                ),
                new GUIContent("Knot Name")
            );
        }

        // =====================================
        // Number Branch
        // =====================================

        else if (selectedType ==
         DialogueTrigger.DialogueLogicType.NumberBranch)
        {
            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "inkConditionVariable"
                ),
                new GUIContent("Ink Variable")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "numberComparison"
                ),
                new GUIContent("Comparison")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "targetNumber"
                ),
                new GUIContent("Target Number")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "trueKnotName"
                ),
                new GUIContent("True Knot")
            );

            EditorGUILayout.PropertyField(
                serializedObject.FindProperty(
                    "falseKnotName"
                ),
                new GUIContent("False Knot")
            );
        }

        serializedObject.ApplyModifiedProperties();
    }
}