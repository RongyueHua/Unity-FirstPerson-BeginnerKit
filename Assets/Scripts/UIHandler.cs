using Ink.Runtime;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;

public class UIHandler : MonoBehaviour
{
    public UIDocument uiDocument;

    private Label speakerLabel;
    private Label dialogueLabel;

    private VisualElement choicePanel;
    private VisualElement dialoguePanel;
    private VisualElement speakerPanel;

    private Label interactionPrompt;

    void Awake()
    {
        VisualElement root = uiDocument.rootVisualElement;

        speakerLabel = root.Q<Label>("SpeakerLabel");
        dialogueLabel = root.Q<Label>("DialogueLabel");

        choicePanel = root.Q<VisualElement>("ChoicePanel");
        dialoguePanel = root.Q<VisualElement>("DialoguePanel");
        speakerPanel = root.Q<VisualElement>("SpeakerPanel");

        interactionPrompt = root.Q<Label>("InteractionPrompt");

        interactionPrompt.style.display = DisplayStyle.None;

        HideDialogueUI();
    }

    public void DisplayDialogue(string text, string speaker, string expression)
    {
        dialoguePanel.style.display = DisplayStyle.Flex;
        speakerPanel.style.display = DisplayStyle.Flex;
        choicePanel.style.display = DisplayStyle.Flex;

        speakerLabel.text = speaker;
        dialogueLabel.text = text;
    }


    public void DisplayChoices(
        List<Choice> choices,
        System.Action<int> onChoiceSelected
    )
    {
        choicePanel.Clear();

        foreach (Choice choice in choices)
        {
            Button button = new Button();

            button.text = choice.text;

            int choiceIndex = choice.index;

            button.clicked += () =>
            {
                onChoiceSelected(choiceIndex);
            };

            choicePanel.Add(button);
        }
    }


    public void HideDialogueUI()
    {
        dialoguePanel.style.display = DisplayStyle.None;
        speakerPanel.style.display = DisplayStyle.None;
        choicePanel.style.display = DisplayStyle.None;
    }


    public void SetInteractionPromptPosition(Vector2 position)
    {
        interactionPrompt.style.left = position.x;
        interactionPrompt.style.top = position.y;
    }

    public void ShowInteractionPrompt()
    {
        interactionPrompt.style.display = DisplayStyle.Flex;
    }

    public void HideInteractionPrompt()
    {
        interactionPrompt.style.display = DisplayStyle.None;
    }
}