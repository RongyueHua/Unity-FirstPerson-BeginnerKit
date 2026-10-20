
using Debug = UnityEngine.Debug;
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerInteractor : MonoBehaviour
{
    public Camera playerCamera;
    public float interactionDistance = 3f;
    public PlayerStateController playerStateController;
    public UIHandler uiHandler;


    private NPCInteractable currentNPC;

    void Update()
    {
        if (playerStateController.currentState !=
            PlayerStateController.PlayerState.Exploration)
        {
            SetCurrentNPC(null);
            return;
        }

        DetectNPC();

        if (currentNPC != null)
        {
            UpdateInteractionPromptPosition();
        }

        if (currentNPC != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            currentNPC.Interact();
        }
    }


    void DetectNPC()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance
        ))
        {
            NPCInteractable npc =
                hit.collider.GetComponentInParent<NPCInteractable>();

            if (npc != null && npc.CanShowPrompt())
            {
                SetCurrentNPC(npc);
                return;
            }
        }

        SetCurrentNPC(null);
    }

    void SetCurrentNPC(NPCInteractable npc)
    {
        if (currentNPC == npc)
        {
            return;
        }

        currentNPC = npc;

        if (currentNPC != null)
        {
            uiHandler.ShowInteractionPrompt();

            Debug.Log("现在可以交互：" + currentNPC.name);
        }
        else
        {
            uiHandler.HideInteractionPrompt();

            Debug.Log("现在没有可交互 NPC");
        }
    }



    void UpdateInteractionPromptPosition()
    {
        if (currentNPC.interactionPromptPoint == null)
        {
            return;
        }

        Vector3 screenPosition =
            playerCamera.WorldToScreenPoint(
                currentNPC.interactionPromptPoint.position
            );

        Vector2 uiPosition = new Vector2(
            screenPosition.x,
            Screen.height - screenPosition.y
        );

        uiHandler.SetInteractionPromptPosition(uiPosition);
    }
}
