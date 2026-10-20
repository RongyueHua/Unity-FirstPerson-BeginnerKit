using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;
using System.Collections;
using Unity.Cinemachine;

public class PlayerStateController : MonoBehaviour
{
    public enum PlayerState
    {
        Exploration,
        Dialogue
    }

    public PlayerState currentState = PlayerState.Exploration;

    public StarterAssetsInputs starterAssetsInputs;
    public FirstPersonController firstPersonController;

    public Transform cameraRoot;
    public float dialogueTurnSpeed = 5f;

    public CinemachineCamera playerFollowCamera;
    public CinemachineCamera dialogueCamera;


    private Coroutine lookCoroutine;
    private Transform currentDialogueLookTarget;



    public void EnterDialogue()
    {
        EnterDialogue(null);
    }


    public void EnterDialogue(Transform lookTarget)
    {
        currentState = PlayerState.Dialogue;

        starterAssetsInputs.MoveInput(Vector2.zero);
        starterAssetsInputs.LookInput(Vector2.zero);
        starterAssetsInputs.JumpInput(false);
        starterAssetsInputs.SprintInput(false);

        firstPersonController.enabled = false;

        currentDialogueLookTarget = lookTarget;

        if (lookTarget != null)
        {
            dialogueCamera.LookAt = lookTarget;
            dialogueCamera.Priority = 20;

            LookAtDialogueTarget(lookTarget);
        }
    }



    public void ExitDialogue()
    {
        currentState = PlayerState.Exploration;

        starterAssetsInputs.MoveInput(Vector2.zero);
        starterAssetsInputs.LookInput(Vector2.zero);
        starterAssetsInputs.JumpInput(false);
        starterAssetsInputs.SprintInput(false);

        if (currentDialogueLookTarget != null)
        {
            float targetPitch =
                CalculatePitchToTarget(currentDialogueLookTarget);

            firstPersonController.SetCameraPitch(targetPitch);
        }

        dialogueCamera.Priority = 0;
        dialogueCamera.LookAt = null;

        currentDialogueLookTarget = null;

        firstPersonController.enabled = true;
    }




    public void LookAtDialogueTarget(Transform target)
    {
        if (target == null)
            return;

        if (lookCoroutine != null)
            StopCoroutine(lookCoroutine);

        lookCoroutine = StartCoroutine(
            RotateTowardsTarget(target)
        );
    }



    private IEnumerator RotateTowardsTarget(Transform target)
    {
        Vector3 direction = target.position - cameraRoot.position;

        Vector3 horizontalDirection =
            new Vector3(direction.x, 0f, direction.z);

        if (horizontalDirection.sqrMagnitude < 0.001f)
        {
            yield break;
        }

        Quaternion targetBodyRotation =
            Quaternion.LookRotation(horizontalDirection);

        while (Quaternion.Angle(transform.rotation, targetBodyRotation) > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetBodyRotation,
                dialogueTurnSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.rotation = targetBodyRotation;

        lookCoroutine = null;
    }

    //为了与FirstPersonController同步而进行计算
    private float CalculatePitchToTarget(Transform target)
    {
        Vector3 direction =
            target.position - cameraRoot.position;

        float horizontalDistance =
            new Vector2(direction.x, direction.z).magnitude;

        float pitch = -Mathf.Atan2(
            direction.y,
            horizontalDistance
        ) * Mathf.Rad2Deg;

        return pitch;
    }

}