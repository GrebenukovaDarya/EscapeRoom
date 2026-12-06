using UnityEngine;

public class ShapeBox : MonoBehaviour
{
    public GameObject shapePrefab;
    public int maxShapesInBox = 1; // Всегда 1 фигура
    public string shapeLayerName = "Shape"; // Слой фигур

    private int currentShapesInBox = 0;

    void Start()
    {
        CheckAndSpawn();
    }

    public void CheckAndSpawn()
    {
        currentShapesInBox = 0;
        foreach (Transform child in transform)
        {
            if (child.GetComponent<PuzzleShape>() != null)
            {
                currentShapesInBox++;
            }
        }

        // Спавним ровно одну фигуру, прямо в центре ящика
        if (currentShapesInBox == 0)
        {
            GameObject newShape = Instantiate(shapePrefab, transform.position, Quaternion.identity, transform);
            newShape.name = shapePrefab.name + "_Spawned";

            // Принудительно назначаем слой
            int layerIndex = LayerMask.NameToLayer(shapeLayerName);
            if (layerIndex != -1)
            {
                newShape.layer = layerIndex;
                foreach (Transform child in newShape.transform)
                {
                    child.gameObject.layer = layerIndex;
                }
            }
        }
    }

    // Этот метод будет вызываться, когда фигуру успешно поставят на поле
    public void SpawnNewShape()
    {
        // Если в ящике пусто, создаем новую
        CheckAndSpawn();
    }
}