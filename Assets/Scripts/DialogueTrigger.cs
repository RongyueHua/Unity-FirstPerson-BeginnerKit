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

    public InkCondition.NumberComparison numberComparison;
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
            if (!InkCondition.TryReadBool(
                dialogueManager,
                inkConditionVariable,
                out bool boolValue,
                true
            ))
            {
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
            InkCondition condition = CreateBoolCondition();

            if (!condition.TryEvaluate(
                dialogueManager,
                out bool passed,
                true
            ) || !passed)
            {
                return;
            }
        }

        // =====================================
        // Number Condition
        // =====================================

        if (logicType == DialogueLogicType.NumberCondition)
        {
            InkCondition condition = CreateNumberCondition();

            if (!condition.TryEvaluate(
                dialogueManager,
                out bool passed,
                true
            ) || !passed)
            {
                return;
            }
        }

        // =====================================
        // Number Branch
        // =====================================

        if (logicType == DialogueLogicType.NumberBranch)
        {
            InkCondition condition = CreateNumberCondition();

            if (!condition.TryEvaluate(
                dialogueManager,
                out bool conditionPassed,
                true
            ))
            {
                return;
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

    private InkCondition CreateBoolCondition()
    {
        return new InkCondition
        {
            variableName = inkConditionVariable,
            kind = InkCondition.Kind.Bool,
            expectedBoolValue = expectedBoolValue
        };
    }

    private InkCondition CreateNumberCondition()
    {
        return new InkCondition
        {
            variableName = inkConditionVariable,
            kind = InkCondition.Kind.Number,
            comparison = numberComparison,
            targetNumber = targetNumber
        };
    }
}
