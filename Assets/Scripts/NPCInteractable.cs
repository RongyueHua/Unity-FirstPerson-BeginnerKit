using System.Collections.Generic;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class NPCInteractable : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public string knotName;
    public Transform dialogueLookTarget;

    public Transform interactionPromptPoint;

    public List<InkCondition> conditions = new List<InkCondition>();

    public enum OnFailMode
    {
        NotInteractable,
        AlternateKnot
    }

    public OnFailMode onFailMode = OnFailMode.NotInteractable;

    public string fallbackKnotName;

    public bool CanShowPrompt()
    {
        if (ConditionsPass(false))
        {
            return true;
        }

        return onFailMode == OnFailMode.AlternateKnot;
    }

    public void Interact()
    {
        if (ConditionsPass(true))
        {
            StartDialogue(knotName);
            return;
        }

        if (onFailMode == OnFailMode.AlternateKnot)
        {
            if (string.IsNullOrEmpty(fallbackKnotName))
            {
                Debug.LogWarning(
                    name + " AlternateKnot 的 fallbackKnotName 为空，已跳过对话"
                );
                return;
            }

            StartDialogue(fallbackKnotName);
        }
    }

    private bool ConditionsPass(bool logWarning)
    {
        return InkCondition.AllPass(
            conditions,
            dialogueManager,
            logWarning
        );
    }

    private void StartDialogue(string knot)
    {
        dialogueManager.StartDialogueFromKnot(
            knot,
            dialogueLookTarget
        );
    }
}
