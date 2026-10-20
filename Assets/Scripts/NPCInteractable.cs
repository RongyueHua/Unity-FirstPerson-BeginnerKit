using UnityEngine;
using Debug = UnityEngine.Debug;

public class NPCInteractable : MonoBehaviour
{
    public DialogueManager dialogueManager;

    public string knotName;
    public Transform dialogueLookTarget;

    public Transform interactionPromptPoint;

    public void Interact()
    {
        dialogueManager.StartDialogueFromKnot(
            knotName,
            dialogueLookTarget
        );
    }
}
