using Debug = UnityEngine.Debug;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public string knotName;
    public Transform dialogueLookTarget;

    public enum TriggerMode
    {
        MouseClick,
        EnterArea
    }

    public enum DialogueLogicType
    {
        None,
        BoolCondition,
        BoolBranch,
        NumberCondition,
        NumberBranch
    }

    public DialogueLogicType logicType = DialogueLogicType.None;

    public TriggerMode triggerMode;

    public bool repeatable = true;

    private bool hasTriggered = false;

    public string triggerID;

    public bool HasTriggered
    {
        get { return hasTriggered; }
    }

    public void SetTriggered(bool value)
    {
        hasTriggered = value;
    }


    public string inkConditionVariable;
    public bool expectedBoolValue = true;

    public string trueKnotName;
    public string falseKnotName;

    public enum NumberComparison
    {
        Equal,
        NotEqual,
        Greater,
        GreaterOrEqual,
        Less,
        LessOrEqual
    }

    public NumberComparison numberComparison;
    public float targetNumber;


    private void OnMouseDown()
    {
        if (triggerMode != TriggerMode.MouseClick)
        {
            return;
        }

        TryTriggerDialogue();
    }



    private void OnTriggerEnter(Collider other)
    {
        if (triggerMode != TriggerMode.EnterArea)
        {
            return;
        }

        if (!other.CompareTag("Player"))
        {
            return;
        }

        TryTriggerDialogue();
    }


    private void TryTriggerDialogue()
    {
        // 1. Once 检查
        if (!repeatable && hasTriggered)
        {
            return;
        }


        // =====================================
        // Bool Branch
        // =====================================

        if (logicType == DialogueLogicType.BoolBranch)
        {
            object value =
                dialogueManager.GetVariable(inkConditionVariable);

            if (!(value is bool boolValue))
            {
                Debug.LogWarning(
                    "Ink Branch 变量不是 bool: " +
                    inkConditionVariable
                );

                return;
            }

            string selectedKnot;

            if (boolValue)
            {
                selectedKnot = trueKnotName;
            }
            else
            {
                selectedKnot = falseKnotName;
            }

            hasTriggered = true;

            Debug.Log(
                "Bool Branch 触发 Knot: " + selectedKnot
            );

            dialogueManager.StartDialogueFromKnot(
                selectedKnot,
                dialogueLookTarget
            );

            return;
        }


        // =====================================
        // Bool Condition
        // =====================================

        if (logicType == DialogueLogicType.BoolCondition)
        {
            object value =
                dialogueManager.GetVariable(inkConditionVariable);

            if (!(value is bool boolValue))
            {
                Debug.LogWarning(
                    "Ink 条件变量不是 bool: " +
                    inkConditionVariable
                );

                return;
            }

            if (boolValue != expectedBoolValue)
            {
                return;
            }
        }

        // =====================================
        // Number Condition
        // =====================================

        if (logicType == DialogueLogicType.NumberCondition)
        {
            object value =
                dialogueManager.GetVariable(inkConditionVariable);

            float numberValue;

            if (value is int intValue)
            {
                numberValue = intValue;
            }
            else if (value is float floatValue)
            {
                numberValue = floatValue;
            }
            else
            {
                Debug.LogWarning(
                    "Ink 条件变量不是数字: " +
                    inkConditionVariable
                );

                return;
            }

            bool conditionPassed = false;

            switch (numberComparison)
            {
                case NumberComparison.Equal:
                    conditionPassed =
                        numberValue == targetNumber;
                    break;

                case NumberComparison.NotEqual:
                    conditionPassed =
                        numberValue != targetNumber;
                    break;

                case NumberComparison.Greater:
                    conditionPassed =
                        numberValue > targetNumber;
                    break;

                case NumberComparison.GreaterOrEqual:
                    conditionPassed =
                        numberValue >= targetNumber;
                    break;

                case NumberComparison.Less:
                    conditionPassed =
                        numberValue < targetNumber;
                    break;

                case NumberComparison.LessOrEqual:
                    conditionPassed =
                        numberValue <= targetNumber;
                    break;
            }

            if (!conditionPassed)
            {
                return;
            }
        }

        // =====================================
        // Number Branch
        // =====================================

        if (logicType == DialogueLogicType.NumberBranch)
        {
            object value =
                dialogueManager.GetVariable(inkConditionVariable);

            float numberValue;

            if (value is int intValue)
            {
                numberValue = intValue;
            }
            else if (value is float floatValue)
            {
                numberValue = floatValue;
            }
            else
            {
                Debug.LogWarning(
                    "Ink Branch 变量不是数字: " +
                    inkConditionVariable
                );

                return;
            }


            bool conditionPassed = false;

            switch (numberComparison)
            {
                case NumberComparison.Equal:
                    conditionPassed =
                        numberValue == targetNumber;
                    break;

                case NumberComparison.NotEqual:
                    conditionPassed =
                        numberValue != targetNumber;
                    break;

                case NumberComparison.Greater:
                    conditionPassed =
                        numberValue > targetNumber;
                    break;

                case NumberComparison.GreaterOrEqual:
                    conditionPassed =
                        numberValue >= targetNumber;
                    break;

                case NumberComparison.Less:
                    conditionPassed =
                        numberValue < targetNumber;
                    break;

                case NumberComparison.LessOrEqual:
                    conditionPassed =
                        numberValue <= targetNumber;
                    break;
            }


            string selectedKnot;

            if (conditionPassed)
            {
                selectedKnot = trueKnotName;
            }
            else
            {
                selectedKnot = falseKnotName;
            }


            hasTriggered = true;

            Debug.Log(
                "Number Branch 触发 Knot: " +
                selectedKnot
            );

            dialogueManager.StartDialogueFromKnot(
                selectedKnot,
                dialogueLookTarget
            );

            return;
        }

        // =====================================
        // 触发成功
        // =====================================

        hasTriggered = true;

        Debug.Log("触发 Dialogue Knot: " + knotName);

        dialogueManager.StartDialogueFromKnot(
            knotName,
            dialogueLookTarget
        );
    }




}