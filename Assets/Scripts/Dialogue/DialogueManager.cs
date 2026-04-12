using UnityEngine;
using TMPro;
using Ink.Runtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Choices UI")]
    [SerializeField] private GameObject[] choices;
    private TextMeshProUGUI[] choicesText;

    private Story currentStory; // To keep track of the current Ink File to display

    public bool dialogueIsPlaying { get; private set; }

    private static DialogueManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("Found more than one Dialogue in the scene");
        }
        instance = this;
    }
    
    public static DialogueManager GetInstance()
    {
        return instance;
    }

    private void Start()
    {
        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);

        // We initialize choicesText to be an array of the same lenght as our choices
        choicesText = new TextMeshProUGUI[choices.Length];// get all of the choices text

        // for each choice in the choices array we will initialize corresponding text using index of that choice so that they match
        int index = 0;
        foreach(GameObject choice in choices)
        {
            choicesText[index] = choice.GetComponentInChildren<TextMeshProUGUI>();
            index++;
        }
    }

    // Will handle traversing the logic of the ink stroy
    private void Update()
    {
        // return right away if dialogue isn't playing
        if (!dialogueIsPlaying)
        {
            return;
        }

        // handle continuing to the next line in the dialogue when submit is pressed
        if (InputManager.GetInstance().GetSubmitPressed())
        {
            ContinueStory();
        }
    }


    // Method to enter dialogue mode which we can call from our TriggerDialogue
    public void EnterDialogueMode(TextAsset inkJSON)
    {
        currentStory = new Story(inkJSON.text);

        dialogueIsPlaying= true;
        dialoguePanel.SetActive(true);

        ContinueStory();
    }

    // 1
    private IEnumerator ExitDialogueMode()
    {
        yield return new WaitForSeconds(0.2f);

        dialogueIsPlaying = false;
        dialoguePanel.SetActive(false);
        dialogueText.text = "";
    }

    private void ContinueStory()
    {
        // display first line of our dialogue
        // we can see if there is dialogue to be played - canContinue
        if (currentStory.canContinue)
        {
            // Continue() - gives next line of dialogue - its poping next line out of a STACK
            dialogueText.text = currentStory.Continue();

            // Display choices if any for this dialogue line
            DisplayChoices();
        }
        else // No new lines of story
        {
            // 2
            StartCoroutine(ExitDialogueMode());
        }
    }

    // display choices according ink story
    private void DisplayChoices()
    {
        List<Choice> currentChoices = currentStory.currentChoices;

        // Make sure our UI can support the number of choices coming in
        if (currentChoices.Count > choices.Length)
        {
            Debug.LogError($"More Choices were given that the UI can support.\nNumber of choices given {currentChoices.Count}");
        }

        // Loop through our choices gameobjects in the UI and display them according to the current choices from the ink story
        int index = 0;

        // enable and initilize the choices up to the amount of choices for this line of dialogue
        foreach (Choice choice in currentChoices)
        {
            choices[index].gameObject.SetActive(true);
            choicesText[index].text = choice.text;
            index++;
        }

        // go through the remaining choices the UI supports and make sure they're hidden
        for (int i = index; i < choices.Length; i++)
        {
            choices[i].gameObject.SetActive(false);
        }

        StartCoroutine(SelectFirstChoice());
    }

    private IEnumerator SelectFirstChoice()
    {
        // EventSysten requires we clear it first, then wait
        // for at least one frame before we set current selected object.
        EventSystem.current.SetSelectedGameObject(null);
        yield return new WaitForEndOfFrame();
        EventSystem.current.SetSelectedGameObject(choices[0].gameObject);
    }

    public void MakeChoice(int choiceIndex)
    {
        currentStory.ChooseChoiceIndex(choiceIndex);
    }
}
