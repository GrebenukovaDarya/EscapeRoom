using UnityEngine;

public class GridSlot : MonoBehaviour
{
    public int row, col;
    public bool isOccupied = false;
    public PuzzleShape shapeOnSlot;

    public void Setup(int r, int c, PuzzleGrid grid)
    {
        row = r;
        col = c;
    }

    public void SetOccupied(PuzzleShape shape)
    {
        isOccupied = true;
        shapeOnSlot = shape;
    }
}