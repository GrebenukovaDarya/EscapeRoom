using UnityEngine;
using TMPro;

public class TerminalInput : MonoBehaviour
{
    public WeightItem targetItem;
    public TMP_InputField inputField;
    public int correctWeight;

    public GameObject errorText;
    public GameObject successMark;

    public void CheckInput()
    {
        if (int.TryParse(inputField.text, out int enteredWeight))
        {
            if (enteredWeight == correctWeight)
            {
                // Правильно!
                errorText.SetActive(false);
                successMark.SetActive(true);
                inputField.interactable = false;
                FindObjectOfType<TerminalManager>().CheckAllTerminals();
            }
            else
            {
                // Неправильно
                errorText.SetActive(true);
                inputField.text = "";
            }
        }
    }
}