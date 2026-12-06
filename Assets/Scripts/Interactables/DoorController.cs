using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DoorController : MonoBehaviour
{

    [Header("UI для ввода кода")]
    public GameObject codePanel;
    public TMP_InputField codeInput;
    public TextMeshProUGUI errorText;

    [Header("Подсказка")]
    public GameObject interactPrompt;

    private bool isPlayerNearby = false;

    private void Start()
    {
        if (interactPrompt != null) interactPrompt.SetActive(false);
        if (codePanel != null) codePanel.SetActive(false);
        if (errorText != null) errorText.gameObject.SetActive(false);
    }

    private void Update()
    {
        // Если игрок рядом и нажимает E
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E) && !codePanel.activeSelf)
        {
            OpenCodePanel();
        }
        // Закрыть панель по Escape
        else if (isPlayerNearby && Input.GetKeyDown(KeyCode.Escape) && codePanel.activeSelf)
        {
            CloseCodePanel();
        }
    }

    public void OpenCodePanel()
    {
        codePanel.SetActive(true);
        codeInput.text = "";
        errorText.gameObject.SetActive(false);

        if (interactPrompt != null) interactPrompt.SetActive(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseCodePanel()
    {
        codePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Привязываем этот метод к кнопке "Проверить" в UI
    public void CheckCode()
    {
        string enteredCode = codeInput.text;


        string requiredCode = GameManager.Instance.correctCode;

        if (enteredCode == requiredCode)
        {
            Debug.Log("Код верный! Переход...");
            CloseCodePanel();
            GameManager.Instance.LoadNextRoom();
        }
        else
        {
            errorText.text = "Неверный код!";
            errorText.gameObject.SetActive(true);
            codeInput.text = "";
        }
    }

    // Триггеры для обнаружения игрока
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;

            // Показываем подсказку, если панель ввода ещё не открыта
            if (interactPrompt != null && !codePanel.activeSelf)
            {
                interactPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;

            // Скрываем подсказку при отходе
            if (interactPrompt != null)
            {
                interactPrompt.SetActive(false);
            }

            CloseCodePanel();
        }
    }
}