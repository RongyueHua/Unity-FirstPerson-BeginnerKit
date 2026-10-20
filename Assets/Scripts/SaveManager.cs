using Debug = UnityEngine.Debug;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;



public class SaveManager : MonoBehaviour
{
    public DialogueManager dialogueManager;
    public InputAction saveAction;
    public InputAction loadAction;

    private string savePath;

    void Awake()
    {
        savePath = Path.Combine(
            Application.persistentDataPath,
            "save.json"
        );

        Debug.Log("存档位置：" + savePath);
    }

    void Start()
    {
        saveAction.Enable();
        loadAction.Enable();
    }

    void Update()
    {
        if (saveAction.WasPressedThisFrame())
        {
            SaveGame();
        }

        if (loadAction.WasPressedThisFrame())
        {
            LoadGame();
        }
    }


    public void SaveGame()
    {
        GameSaveData data = dialogueManager.GetSaveData();

        DialogueTrigger[] triggers =
            FindObjectsByType<DialogueTrigger>(
                FindObjectsSortMode.None
            );

        List<string> triggeredIDs = new List<string>();

        foreach (DialogueTrigger trigger in triggers)
        {
            if (!trigger.repeatable &&
                trigger.HasTriggered &&
                !string.IsNullOrEmpty(trigger.triggerID))
            {
                triggeredIDs.Add(trigger.triggerID);
            }
        }

        data.triggeredDialogueIDs = triggeredIDs.ToArray();

        string json = JsonUtility.ToJson(data, true);

        File.WriteAllText(savePath, json);

        Debug.Log("游戏保存成功");
    }


    public void LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("没有找到存档");
            return;
        }

        string json = File.ReadAllText(savePath);

        GameSaveData data =
            JsonUtility.FromJson<GameSaveData>(json);

        dialogueManager.LoadSaveData(data);

        DialogueTrigger[] triggers =
    FindObjectsByType<DialogueTrigger>(
        FindObjectsSortMode.None
    );

        foreach (DialogueTrigger trigger in triggers)
        {
            if (trigger.repeatable)
            {
                continue;
            }

            bool wasTriggered = false;

            if (data.triggeredDialogueIDs != null)
            {
                foreach (string id in data.triggeredDialogueIDs)
                {
                    if (id == trigger.triggerID)
                    {
                        wasTriggered = true;
                        break;
                    }
                }
            }

            trigger.SetTriggered(wasTriggered);
        }

        Debug.Log("游戏读取成功");
    }



}