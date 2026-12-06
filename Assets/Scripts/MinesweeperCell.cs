using UnityEngine;
using TMPro;

public class MinesweeperCell : MonoBehaviour
{
    public bool isMine = false;
    public int row, col;
    public bool isStartOrEnd = false;
    public bool isRevealed = false;

    public MeshRenderer meshRenderer;
    public TextMeshPro textDisplay;

    public void Init(bool mine, int r, int c, MinesweeperGrid manager)
    {
        isMine = mine;
        row = r;
        col = c;
        isRevealed = false;

        if (meshRenderer != null)
            meshRenderer.material.color = Color.cyan; // Стартовый цвет

        if (textDisplay != null)
        {
            textDisplay.text = "";
            // Принудительно поворачиваем текст "лицом" к камере и поднимаем над полом
            //textDisplay.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            //textDisplay.transform.localPosition = new Vector3(0f, 0.1f, 0f);
        }
    }

    public void Reveal(int neighborMinesCount, string codeChar = "")
    {
        if (isRevealed) return; // Защита от повторного открытия
        isRevealed = true;

        Debug.Log($"Клетка [{row}, {col}] открыта! Цвет меняется на зеленый.");

        if (isMine)
        {
            if (meshRenderer != null) meshRenderer.material.color = Color.red;
            return;
        }

        if (meshRenderer != null) meshRenderer.material.color = new Color(0.7f, 0.9f, 0.7f);

        if (textDisplay != null)
        {
            if (!string.IsNullOrEmpty(codeChar))
            {
                textDisplay.text = codeChar;
                textDisplay.color = Color.blue;
            }
            else
            {
                // Если мин 0, выводим пустую строку, чтобы не было "0"
                textDisplay.text = neighborMinesCount > 0 ? neighborMinesCount.ToString() : "";
                textDisplay.color = Color.black;
            }
        }
    }

    public void ResetCell()
    {
        isRevealed = false;
        if (meshRenderer != null) meshRenderer.material.color = Color.cyan;
        if (textDisplay != null) textDisplay.text = "";
    }
}