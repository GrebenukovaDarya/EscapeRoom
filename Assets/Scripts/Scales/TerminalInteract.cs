using UnityEngine;

public class TerminalInteract : MonoBehaviour
{
    [Header("Ссылки")]
    public Canvas canvasTerminal; // Перетащите сюда Canvas_Terminal
    public CanvasGroup canvasGroup; // Перетащите сюда Canvas_Terminal (на котором висит Canvas Group)

    [Header("Настройки")]
    public float interactRange = 3f;
    private bool isPlayerNearby = false;

    void Start()
    {
        // При старте игры панель видна, но кликать по ней нельзя
        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            // Если хотите, чтобы она была полупрозрачной, пока игрок далеко:
            // canvasGroup.alpha = 0.5f; 
        }
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            OpenTerminal();
        }
    }

    void OpenTerminal()
    {
        // Разблокируем мышку
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Делаем панель кликабельной
        if (canvasGroup != null)
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.alpha = 1f; // Делаем полностью непрозрачной
        }

        // (Опционально) Отключаем управление игроком, чтобы он не бегал
        // FindObjectOfType<PlayerController>().enabled = false;
    }

    // Этот метод вызывается кнопкой "Ввод"
    public void CloseTerminal()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Панель остается видимой, но перестает реагировать на клики
        if (canvasGroup != null)
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            // Если нужно, верните полупрозрачность:
            // canvasGroup.alpha = 0.5f; 
        }

        // Включаем управление игроком обратно
        // FindObjectOfType<PlayerController>().enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) isPlayerNearby = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            CloseTerminal(); // Закрываем, если игрок отошел
        }
    }
}