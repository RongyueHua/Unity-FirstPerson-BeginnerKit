using System;

[Serializable]
public class GameSaveData
{
    public string inkState;

    public string dialogueText;
    public string speaker;
    public string expression;

    public PlayerStateController.PlayerState playerState;

    public string[] triggeredDialogueIDs;

}