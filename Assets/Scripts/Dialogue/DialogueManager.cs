using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class DialogueManager : MonoBehaviour
{
    [Header("UI Ссылки")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI dialogueText;
    public UnityEngine.UI.Image portraitImage;
    public TextMeshProUGUI continueHint;

    [Header("Сценарии (Диалоги)")]
    public DialogueData currentDialogue; // Сюда в инспекторе перетащим диалог этой комнаты

    private Queue<DialogueLine> dialogueQueue = new Queue<DialogueLine>();
    private bool isDialogueActive = false;

    void Start()
    {
        dialoguePanel.SetActive(false);

        // Запускаем диалог при старте сцены
        if (currentDialogue != null)
        {
            StartDialogue(currentDialogue);
        }
    }

    void Update()
    {
        // Если диалог активен и нажали Пробел
        if (isDialogueActive && Input.GetKeyDown(KeyCode.Space))
        {
            DisplayNextLine();
        }

        // Перезапуск диалога на клавишу R (если он закрыт)
        if (Input.GetKeyDown(KeyCode.R) && !isDialogueActive)
        {
            RestartCurrentDialogue();
        }
    }

    public void StartDialogue(DialogueData dialogue)
    {
        if (dialogue == null || dialogue.lines.Count == 0) return;

        dialoguePanel.SetActive(true);
        isDialogueActive = true;

        // Блокируем управление игроком (опционально, но лучше)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        // Time.timeScale = 0f; // Если хотите остановить игру полностью

        dialogueQueue.Clear();
        foreach (var line in dialogue.lines)
        {
            dialogueQueue.Enqueue(line);
        }

        DisplayNextLine();
    }

    void DisplayNextLine()
    {
        if (dialogueQueue.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine currentLine = dialogueQueue.Dequeue();

        characterNameText.text = currentLine.characterName;
        dialogueText.text = currentLine.text;

        if (currentLine.characterPortrait != null)
        {
            portraitImage.sprite = currentLine.characterPortrait;
            portraitImage.gameObject.SetActive(true);
        }
        else
        {
            portraitImage.gameObject.SetActive(false);
        }
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        isDialogueActive = false;

        // Возвращаем управление
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Time.timeScale = 1f;
    }

    // Для перезапуска диалога (например, по кнопке или клавише)
    public void RestartCurrentDialogue()
    {
        if (!isDialogueActive)
        {
            StartDialogue(currentDialogue);
        }
    }


}