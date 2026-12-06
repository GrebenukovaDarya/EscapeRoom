using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Настройки текущей комнаты")]
    public int currentRoomIndex = 1;
    public string correctCode = "1234"; // Код для перехода в следующую комнату из ТЕКУЩЕЙ

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LoadNextRoom()
    {
        currentRoomIndex++;
        if (currentRoomIndex <= 4)
        {
            string sceneName = "Room_" + currentRoomIndex;

            Destroy(gameObject);

            SceneManager.LoadScene(sceneName);
        }
    }
}