using TMPro;
using UnityEngine;

public class TerminalManager : MonoBehaviour
{
    public TerminalInput[] terminals;
    public GameObject doorCodeText; // 3D-текст, где по€витс€ код двери (0102)

    private int solvedCount = 0;

    public void CheckAllTerminals()
    {
        solvedCount++;
        if (solvedCount >= terminals.Length)
        {

            if (doorCodeText != null)
            {
                doorCodeText.gameObject.SetActive(true);
                doorCodeText.GetComponent<TextMeshPro>().text = " од от двери: 9406";
            }
        }
    }
}