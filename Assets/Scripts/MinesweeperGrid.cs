using UnityEngine;
using UnityEngine.SceneManagement;

public class MinesweeperGrid : MonoBehaviour
{
    [Header("Настройки сетки")]
    public GameObject cellPrefab;
    public int rows = 5;
    public int cols = 7;
    public float cellSize = 2.2f;

    [Header("Код для выхода")]
    public string finalCode = "2010";
    //public string finalCode = "0102";

    private MinesweeperCell[,] grid;
    private Transform playerTransform;
    private MinesweeperCell currentActiveCell = null;

    private int totalSafeCells = 0; // Сколько всего безопасных клеток
    private int openedSafeCells = 0; // Сколько уже открыто
    private bool isPuzzleSolved = false; // Решена ли головоломка

    // Центр сетки, чтобы удобно считать координаты
    private Vector3 gridCenter;
    private Vector3 startPos;

    // Карта комнаты 5 на 7
    private int[,] mapData = new int[5, 7]
    {
        { 0,1,1,1,1,1,0 }, // Ряд 0 (Старт - у спавна на Z = 10)
        { 0,1,1,1,0,1,0 }, // Ряд 1
        { 0,1,0,0,0,1,0 }, // Ряд 2
        { 0,1,0,1,1,1,0 }, // Ряд 3
        { 0,1,1,1,0,0,0 }  // Ряд 4 (Финиш - у двери на Z = -10)
    };

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;

        GenerateGrid();
    }

    void GenerateGrid()
    {
        grid = new MinesweeperCell[rows, cols];
        gridCenter = transform.position;

        //// Вычисляем левый нижний угол сетки
        //startPos = gridCenter - new Vector3((cols - 1) * cellSize / 2f, 0, (rows - 1) * cellSize / 2f);

        // ВЫЧИСЛЯЕМ ЛЕВЫЙ ВЕРХНИЙ УГОЛ (СПАВН)
        startPos = gridCenter - new Vector3((cols - 1) * cellSize / 2f, 0, -(rows - 1) * cellSize / 2f);

        totalSafeCells = 0;


        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                //Vector3 spawnPos = startPos + new Vector3(c * cellSize, 0, r * cellSize);
                //Vector3 spawnPos = startPos + new Vector3(c * cellSize, 0, -r * cellSize);
                //GameObject cellObj = Instantiate(cellPrefab, spawnPos, Quaternion.identity, transform);
                Vector3 spawnPos = startPos + new Vector3(c * cellSize, 0, -r * cellSize);
                GameObject cellObj = Instantiate(cellPrefab, spawnPos, Quaternion.identity, transform);

                bool isMine = (mapData[r, c] == 0);

                if (!isMine) totalSafeCells++;

                // Делаем старт и финиш безопасными
                //bool isStart = (r == 0 && (c == 1 || c == 2 || c == 3));
                //bool isEnd = (r == 4 && (c == 1 || c == 2 || c == 3));
                bool isStart = (r == 0 && (c == 1 || c == 2 || c == 3));
                bool isEnd = (r == 4 && (c == 1 || c == 2 || c == 3));


                MinesweeperCell cell = cellObj.GetComponent<MinesweeperCell>();


                // Логика теперь работает через математику.
                cell.Init(isMine, r, c, this);
                cell.isStartOrEnd = isStart || isEnd;

                grid[r, c] = cell;
            }
        }
    }

    void Update()
    {
        if (playerTransform == null || grid == null || isPuzzleSolved) return;
        //if (playerTransform == null || grid == null) return;

        Vector3 playerPos = playerTransform.position;
        MinesweeperCell closestCell = null;
        float minDistance = float.MaxValue;

        // Ищем ближайшую клетку ко всем сеткам
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                MinesweeperCell cell = grid[r, c];
                if (cell == null) continue;

                // Считаем расстояние только по горизонтали (X и Z)
                float dist = Vector2.Distance(
                    new Vector2(playerPos.x, playerPos.z),
                    new Vector2(cell.transform.position.x, cell.transform.position.z)
                );

                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestCell = cell;
                }
            }
        }

        // Если игрок находится близко к центру какой-то клетки
        // (0.9f — это чуть меньше половины клетки, чтобы не срабатывало на соседние)
        if (closestCell != null && minDistance < (cellSize / 2f))
        {
            if (closestCell != currentActiveCell)
            {
                currentActiveCell = closestCell;

                if (!currentActiveCell.isRevealed)
                {
                    OnPlayerSteppedOnCell(currentActiveCell);
                }
            }
        }
        else
        {
            currentActiveCell = null;
        }
    }
    //void Update()
    //{
    //    if (playerTransform == null || grid == null) return;

    //    Vector3 playerPos = playerTransform.position;

    //    // Сдвигаем на половину клетки для точности
    //    float offsetX = playerPos.x - startPos.x + (cellSize / 2f);
    //    float offsetZ = startPos.z - playerPos.z + (cellSize / 2f); // МИНУС, так как ряды идут в обратную сторону

    //    int c = Mathf.FloorToInt(offsetX / cellSize);
    //    int r = Mathf.FloorToInt(offsetZ / cellSize);

    //    // Проверяем, что мы не вышли за пределы
    //    if (r >= 0 && r < rows && c >= 0 && c < cols)
    //    {
    //        MinesweeperCell cellUnderPlayer = grid[r, c];

    //        if (cellUnderPlayer != currentActiveCell)
    //        {
    //            currentActiveCell = cellUnderPlayer;

    //            if (!currentActiveCell.isRevealed)
    //            {
    //                OnPlayerSteppedOnCell(currentActiveCell);
    //            }
    //        }
    //    }
    //    else
    //    {
    //        currentActiveCell = null;
    //    }
    //}



    public void OnPlayerSteppedOnCell(MinesweeperCell cell)
    {
        // Если головоломка уже решена, не реагируем на шаги
        if (isPuzzleSolved) return;

        if (cell.isMine)
        {
            Debug.Log("Бум! Игрок наступил на мину.");
            ResetPuzzle();
            return;
        }

        // Если клетка еще не открыта, открываем и увеличиваем счетчик
        if (!cell.isRevealed)
        {
            int neighborMines = CountNeighborMines(cell.row, cell.col);
            cell.Reveal(neighborMines);
            openedSafeCells++;

            Debug.Log($"Открыто {openedSafeCells} из {totalSafeCells}");

            // Проверяем, все ли безопасные клетки открыты
            CheckWinCondition();
        }
    }

    int CountNeighborMines(int r, int c)
    {
        int count = 0;
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                int checkRow = r + i;
                int checkCol = c + j;
                if (checkRow >= 0 && checkRow < rows && checkCol >= 0 && checkCol < cols)
                {
                    if (i == 0 && j == 0) continue;
                    if (grid[checkRow, checkCol].isMine) count++;
                }
            }
        }
        return count;
    }

    void ResetPuzzle()
    {
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                grid[r, c].ResetCell();
            }
        }

        if (playerTransform != null)
        {
            GameObject spawnPoint = GameObject.FindWithTag("SpawnPoint");
            if (spawnPoint != null)
            {
                playerTransform.position = spawnPoint.transform.position;
                Rigidbody rb = playerTransform.GetComponent<Rigidbody>();
                if (rb != null) rb.linearVelocity = Vector3.zero;
            }
        }
    }

    void CheckWinCondition()
    {
        if (openedSafeCells >= totalSafeCells && !isPuzzleSolved)
        {
            PuzzleSolved();
        }
    }

    void PuzzleSolved()
    {
        isPuzzleSolved = true;
        Debug.Log("Головоломка решена! Появляется код.");

        // Создаем массив из 4-х центральных клеток
        MinesweeperCell[] codeCells = new MinesweeperCell[]
        {
            grid[2, 3],
            grid[2, 4],
            grid[3, 3],
            grid[3, 4]
        };

        // Проходимся по ним и принудительно меняем цвет и текст
        for (int i = 0; i < codeCells.Length; i++)
        {
            MinesweeperCell c = codeCells[i];

            // 1. Красим в желтый
            if (c.meshRenderer != null)
                c.meshRenderer.material.color = Color.yellow;

            // 2. Принудительно выводим цифру (игнорируя логику мин)
            if (c.textDisplay != null)
            {
                c.textDisplay.text = finalCode[i].ToString();
                c.textDisplay.color = Color.black;
                //c.textDisplay.fontSize = 10; 
            }

            // 3. Помечаем как открытую, чтобы на неё нельзя было наступить
            c.isRevealed = true;
        }
    }
}