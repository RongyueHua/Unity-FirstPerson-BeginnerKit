using Ink.Runtime;
using Ink.UnityIntegration;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

using Debug = UnityEngine.Debug;

public class DialogueManager : MonoBehaviour
{
    //公共声明
    public InkFile inkFile;
    public InputAction[] ChoiceActions;
    public UIHandler uiHandler;
    public InputAction ContinueDialogue;
    public InputAction FinishExploration;

    public PlayerStateController playerStateController;


    //只读
    public string CurrentSpeaker
    {
        get { return currentSpeaker; }
    }

    public string CurrentExpression
    {
        get { return currentExpression; }
    }

    public string CurrentDialogueText
    {
        get { return currentDialogueText; }
    }


    //私有声明
    private Story story;
    private string currentSpeaker;//tag记录：当前是谁在说话
    private string currentExpression; //tag记录：当前是什么表情

    private string currentDialogueText; //记住“当前正在显示的内容”


    void Start()
    {
        foreach (InputAction action in ChoiceActions)
        {
            action.Enable();
        }

        ContinueDialogue.Enable();

        StartStory();

        playerStateController.ExitDialogue();
        uiHandler.HideDialogueUI();
    }


    // 阶段一
    void StartStory()
    {
        story = new Story(inkFile.storyJson);

        story.BindExternalFunctionGeneral(
            "startExploration",
            (object[] args) =>
            {
                StartExploration();
                return null;
            }
        );

        story.ObserveVariable(
            "relationship",
            OnRelationshipChanged
        );

        TestInkFunction();
    }

    void ContinueStory()
    {
        if (story.canContinue)
        {
            string text = story.Continue();

            // 如果startExploration()，就不要再继续下一句了
            if (playerStateController.currentState !=
                PlayerStateController.PlayerState.Dialogue)
            {
                return;
            }

            HandleTags();
            DisplayCurrentLine(text);
            DisplayChoices();
        }
        else
        {
            EndStory();
        }
    }

    void EndStory()
    {
        playerStateController.ExitDialogue();

        uiHandler.HideDialogueUI();

        Debug.Log("Dialogue ended.");
    }





    // 阶段二：选项
    void DisplayChoices()
    {
        uiHandler.DisplayChoices(
            story.currentChoices,
            ChooseChoice
        );
    }

    public void ChooseChoice(int choiceIndex)
    {
        string choiceText = story.currentChoices[choiceIndex].text;
        story.ChooseChoiceIndex(choiceIndex);
        ContinueStory();
        //TestVariables();
    }

    void Update()
    {
        // 探索状态
        if (playerStateController.currentState !=
            PlayerStateController.PlayerState.Dialogue)
        {
            return;
        }

        // 对话状态
        for (int i = 0; i < ChoiceActions.Length; i++)
        {
            if (ChoiceActions[i].WasPressedThisFrame() &&
                story.currentChoices.Count > i)
            {
                ChooseChoice(i);
                break;
            }
        }


        if (ContinueDialogue.WasPressedThisFrame() &&
            story.currentChoices.Count == 0)
        {
            ContinueStory();
        }



    }





    // 阶段三：tags
    void HandleTags()
    {
        foreach (string tag in story.currentTags)
        {
            string[] splitTag = tag.Split(':'); //tag在ink中的写作形式#speaker: Friend

            string tagKey = splitTag[0].Trim(); //提取tag类型
            string tagValue = splitTag[1].Trim(); //提取该类型的内容

            switch (tagKey) //根据不同tag类型执行不同代码 
            {
                case "speaker":
                    currentSpeaker = tagValue;
                    Debug.Log("当前说话角色：" + tagValue);
                    break;

                case "expression":
                    currentExpression = tagValue;
                    Debug.Log("当前角色表情：" + tagValue);
                    break;

                default:
                    Debug.Log("未知 Tag：" + tag);
                    break;
            }
        }
    }

    void DisplayCurrentLine(string text)
    {
        currentDialogueText = text;

        uiHandler.DisplayDialogue(
            text,
            currentSpeaker,
            currentExpression
        );
    }







    //阶段四：变量Variable
    /*已知本story中有四个变量和一个常数：
    VAR relationship = 0
    VAR hasKey = false
    VAR playerName = "Player"
    VAR testNumber = 2

    CONST maxRelationship = 5
    */
    public object GetVariable(string variableName)
    {
        return story.variablesState[variableName];
    }

    public void SetVariable(string variableName, object value)
    {
        story.variablesState[variableName] = value;
    }

    void OnRelationshipChanged(string variableName, object newValue)
    {
        Debug.Log(
            variableName + " changed to " + newValue
        );
    }









    //阶段五：Function
    void TestInkFunction()
    {
        object result = story.EvaluateFunction(  //EvaluateFunction是Ink中定义的加法函数
            "add",
            5,
            3
        );

        Debug.Log("Ink Function result = " + result);
    }

    void StartExploration()
    {
        playerStateController.ExitDialogue();
        uiHandler.HideDialogueUI();
        Debug.Log("进入 Exploration Mode");
    }

    public void StartDialogueFromKnot(string knotName,Transform lookTarget)
    {
        playerStateController.EnterDialogue(lookTarget);

        story.ChoosePathString(knotName);

        ContinueStory();
    }





    //阶段六：Save / Load
    public GameSaveData GetSaveData()
    {
        GameSaveData data = new GameSaveData();

        data.inkState = story.state.ToJson();
        data.dialogueText = currentDialogueText;
        data.speaker = currentSpeaker;
        data.expression = currentExpression;
        data.playerState = playerStateController.currentState;

        return data;
    }

    public void LoadSaveData(GameSaveData data)
    {
        story.state.LoadJson(data.inkState);

        currentDialogueText = data.dialogueText;
        currentSpeaker = data.speaker;
        currentExpression = data.expression;

        if (data.playerState == PlayerStateController.PlayerState.Dialogue)
        {
            playerStateController.EnterDialogue();

            uiHandler.DisplayDialogue(
                currentDialogueText,
                currentSpeaker,
                currentExpression
            );

            DisplayChoices();
        }
        else
        {
            playerStateController.ExitDialogue();

            uiHandler.HideDialogueUI();
        }
    }
    //see SaveManager.cs


}