using System;
using System.Collections.Generic;
using UnityEngine;
using Debug = UnityEngine.Debug;

[Serializable]
public class InkCondition
{
    public enum Kind
    {
        Bool,
        Number
    }

    public enum NumberComparison
    {
        Equal,
        NotEqual,
        Greater,
        GreaterOrEqual,
        Less,
        LessOrEqual
    }

    public string variableName;
    public Kind kind = Kind.Bool;

    public bool expectedBoolValue = true;

    public NumberComparison comparison;
    public float targetNumber;

    public bool Evaluate(DialogueManager dialogueManager)
    {
        if (!TryEvaluate(dialogueManager, out bool passed))
        {
            return false;
        }

        return passed;
    }

    public bool TryEvaluate(
        DialogueManager dialogueManager,
        out bool passed,
        bool logWarning = false
    )
    {
        passed = false;

        if (kind == Kind.Bool)
        {
            if (!TryReadBool(
                dialogueManager,
                variableName,
                out bool boolValue,
                logWarning
            ))
            {
                return false;
            }

            passed = boolValue == expectedBoolValue;
            return true;
        }

        if (!TryReadNumber(
            dialogueManager,
            variableName,
            out float numberValue,
            logWarning
        ))
        {
            return false;
        }

        passed = CompareNumber(numberValue);
        return true;
    }

    public static bool TryReadBool(
        DialogueManager dialogueManager,
        string variableName,
        out bool value,
        bool logWarning = false
    )
    {
        value = false;

        if (!TryGetRawValue(
            dialogueManager,
            variableName,
            logWarning,
            out object raw
        ))
        {
            return false;
        }

        if (raw is bool boolValue)
        {
            value = boolValue;
            return true;
        }

        if (logWarning)
        {
            Debug.LogWarning(
                "Ink 条件变量不是 bool: " +
                variableName
            );
        }

        return false;
    }

    public static bool TryReadNumber(
        DialogueManager dialogueManager,
        string variableName,
        out float value,
        bool logWarning = false
    )
    {
        value = 0f;

        if (!TryGetRawValue(
            dialogueManager,
            variableName,
            logWarning,
            out object raw
        ))
        {
            return false;
        }

        if (raw is int intValue)
        {
            value = intValue;
            return true;
        }

        if (raw is float floatValue)
        {
            value = floatValue;
            return true;
        }

        if (logWarning)
        {
            Debug.LogWarning(
                "Ink 条件变量不是数字: " +
                variableName
            );
        }

        return false;
    }

    public static bool AllPass(
        IList<InkCondition> conditions,
        DialogueManager dialogueManager,
        bool logWarning = false
    )
    {
        if (conditions == null || conditions.Count == 0)
        {
            return true;
        }

        foreach (InkCondition condition in conditions)
        {
            if (condition == null)
            {
                return false;
            }

            if (!condition.TryEvaluate(
                dialogueManager,
                out bool passed,
                logWarning
            ) || !passed)
            {
                return false;
            }
        }

        return true;
    }

    private bool CompareNumber(float numberValue)
    {
        switch (comparison)
        {
            case NumberComparison.Equal:
                return numberValue == targetNumber;

            case NumberComparison.NotEqual:
                return numberValue != targetNumber;

            case NumberComparison.Greater:
                return numberValue > targetNumber;

            case NumberComparison.GreaterOrEqual:
                return numberValue >= targetNumber;

            case NumberComparison.Less:
                return numberValue < targetNumber;

            case NumberComparison.LessOrEqual:
                return numberValue <= targetNumber;

            default:
                return false;
        }
    }

    private static bool TryGetRawValue(
        DialogueManager dialogueManager,
        string variableName,
        bool logWarning,
        out object raw
    )
    {
        raw = null;

        if (dialogueManager == null)
        {
            if (logWarning)
            {
                Debug.LogWarning("Ink 条件无法评估：DialogueManager 为空");
            }

            return false;
        }

        try
        {
            raw = dialogueManager.GetVariable(variableName);
        }
        catch (Exception)
        {
            if (logWarning)
            {
                Debug.LogWarning(
                    "Ink 条件变量无法读取: " +
                    variableName
                );
            }

            return false;
        }

        if (raw == null)
        {
            if (logWarning)
            {
                Debug.LogWarning(
                    "Ink 条件变量不存在: " +
                    variableName
                );
            }

            return false;
        }

        return true;
    }
}
