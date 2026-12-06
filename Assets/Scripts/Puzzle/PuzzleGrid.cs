using UnityEngine;
using System.Collections.Generic;

public class PuzzleGrid : MonoBehaviour
{
    [Header("Настройки сетки")]
    public int rows = 5;
    public int cols = 7;
    public float cellSize = 1f;
    public GameObject gridSlotPrefab;

    [Header("UI и Код")]
    public GameObject doorCodeText; // Сюда перетащите 3D-текст на стене
    public string doorCode = "2711"; // Код, который появится

    private GridSlot[,] grid;
    private List<PuzzleShape> placedShapes = new List<PuzzleShape>();

    void Start()
    {
        GenerateGrid();

        // При старте прячем текст с кодом
        if (doorCodeText != null) doorCodeText.SetActive(false);
    }

    void Update()
    {
        // Сброс головоломки на клавишу Delete
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            ResetPuzzle();
        }
    }

    void GenerateGrid()
    {
        grid = new GridSlot[rows, cols];
        Vector3 startPos = transform.position - new Vector3((cols - 1) * cellSize / 2f, 0, (rows - 1) * cellSize / 2f);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector3 spawnPos = startPos + new Vector3(c * cellSize, 0, r * cellSize);
                GameObject slotObj = Instantiate(gridSlotPrefab, spawnPos, Quaternion.identity, transform);
                GridSlot slot = slotObj.GetComponent<GridSlot>();
                slot.Setup(r, c, this);
                grid[r, c] = slot;
            }
        }
    }

    public bool TryPlaceShape(GridSlot slot, PuzzleShape shape)
    {
        if (slot.isOccupied) return false;

        slot.SetOccupied(shape);
        placedShapes.Add(shape);

        // 1. Отвязываем фигуру от игрока (чтобы она не летела за ним)
        shape.transform.SetParent(transform);

        // 2. СНАППИНГ: Выравниваем позицию фигуры по сетке
        Vector3 slotPos = slot.transform.position;

        // Округляем координаты до ближайшего размера клетки
        // Это заставит фигуру примагнититься к сетке
        float snappedX = Mathf.Round(slotPos.x / cellSize) * cellSize;
        float snappedZ = Mathf.Round(slotPos.z / cellSize) * cellSize;

        // Ставим фигуру на сетку (Y + 0.1f, чтобы она лежала на полу, а не в нем)
        shape.transform.position = new Vector3(snappedX, slotPos.y + 0.1f, snappedZ);

        // Фигура не должна вращаться (чтобы не было перекосов)
        shape.transform.rotation = Quaternion.identity;

        // 3. Просим ящик заспавнить новую фигуру
        if (shape.originalParent != null)
        {
            ShapeBox box = shape.originalParent.GetComponent<ShapeBox>();
            if (box != null) box.SpawnNewShape();
        }

        // 4. Помечаем, что фигура стоит на поле
        shape.isPlaced = true;

        CheckWinCondition();
        return true;
    }
    //public bool TryPlaceShape(GridSlot slot, PuzzleShape shape)
    //{
    //    if (slot.isOccupied) return false;

    //    slot.SetOccupied(shape);
    //    placedShapes.Add(shape);

    //    // Ставим фигуру по центру слота (чуть выше, чтобы не сливалась с полом)
    //    shape.transform.position = slot.transform.position + new Vector3(0, 0.1f, 0);

    //    ShapeBox box = shape.originalParent.GetComponent<ShapeBox>();
    //    if (box != null)
    //    {
    //        box.SpawnNewShape(); // Ящик создаст новую фигуру
    //    }

    //    CheckWinCondition();
    //    return true;
    //}

    public void ResetPuzzle()
    {
        Debug.Log("Сброс головоломки...");

        // 1. Возвращаем все фигуры с поля обратно в их ящики
        foreach (var shape in placedShapes)
        {
            if (shape != null)
            {
                shape.transform.SetParent(shape.originalParent);
                shape.transform.position = shape.originalPosition;
                shape.transform.rotation = Quaternion.identity;
                shape.isPlaced = false;

                Rigidbody rb = shape.GetComponent<Rigidbody>();
                if (rb != null) rb.isKinematic = false;
            }
        }
        placedShapes.Clear();

        // 2. Очищаем все слоты сетки
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c].isOccupied = false;
                grid[r, c].shapeOnSlot = null;
            }
        }

        // 3. Прячем код двери
        if (doorCodeText != null) doorCodeText.SetActive(false);

        // 4. Просим ящики проверить наличие фигур
        ShapeBox[] allBoxes = FindObjectsOfType<ShapeBox>();
        foreach (var box in allBoxes)
        {
            box.CheckAndSpawn();
        }
    }

    void CheckWinCondition()
    {
        // Если на поле меньше 5 фигур, условия точно не выполнены
        if (placedShapes.Count < 5) return;

        bool[] typesFound = new bool[6]; // Индексы 1-5
        int type4Count = 0;

        // 1. Считаем типы фигур
        foreach (var shape in placedShapes)
        {
            if (shape.shapeType >= 1 && shape.shapeType <= 5)
                typesFound[shape.shapeType] = true;

            if (shape.shapeType == 4) type4Count++;
        }

        // Проверяем, что есть хотя бы по одной фигуре каждого типа
        bool allTypesPresent = true;
        for (int i = 1; i <= 5; i++)
        {
            if (!typesFound[i]) allTypesPresent = false;
        }

        // 2. Проверяем условие: Тип 1 не должен касаться Типа 3
        bool conflict = false;

        foreach (var shape1 in placedShapes)
        {
            if (shape1.shapeType != 1) continue;

            foreach (var shape3 in placedShapes)
            {
                if (shape3.shapeType != 3) continue;

                // Проверяем расстояние по осям X и Z. 
                // Если разница меньше 1.5f (чуть больше размера клетки), значит они рядом
                float distX = Mathf.Abs(shape1.transform.position.x - shape3.transform.position.x);
                float distZ = Mathf.Abs(shape1.transform.position.z - shape3.transform.position.z);

                if (distX <= cellSize * 1.2f && distZ <= cellSize * 1.2f)
                {
                    conflict = true;
                }
            }
        }

        // 3. Проверяем, что Типа 4 минимум 3 штуки
        bool enoughType4 = type4Count >= 3;

        // --- ФИНАЛЬНАЯ ПРОВЕРКА ---
        if (allTypesPresent && !conflict && enoughType4)
        {
            Debug.Log("Головоломка решена!");

            if (doorCodeText != null)
            {
                doorCodeText.SetActive(true);
                // Меняем текст на нужный код
                TMPro.TextMeshPro tmpro = doorCodeText.GetComponent<TMPro.TextMeshPro>();
                if (tmpro != null) tmpro.text = "Код: " + doorCode;

                // Если вдруг используется обычный UI-текст на 3D-объекте
                MeshRenderer meshRenderer = doorCodeText.GetComponent<MeshRenderer>();
                if (meshRenderer != null && meshRenderer.material != null)
                    meshRenderer.material.color = Color.green;
            }
        }
    }
}