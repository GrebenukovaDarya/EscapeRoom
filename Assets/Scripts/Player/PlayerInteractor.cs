using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public float interactRange = 3f;

    public LayerMask interactableLayer;
    public LayerMask itemLayer;

    [Header("Слой для поля с фигурами (3 комната)")]
    public LayerMask gridLayer;

    // Для 2 комнаты
    private WeightItem heldItem;

    // Для 3 комнаты
    private PuzzleShape heldShape;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            // Если держим фигуру из 3 комнаты
            if (heldShape != null)
            {
                DropShape();
                return;
            }

            // Если держим предмет из 2 комнаты
            if (heldItem == null)
            {
                // 1. Проверяем, не стоим ли мы у весов (2 комната)
                ScalesManager scales = FindScalesNearby();
                if (scales != null)
                {
                    scales.TakeItemsFromScales();
                    return; // Выходим, так как взаимодействие с весами выполнено
                }

                // 2. Пытаемся взять предмет (2 комната)
                TryPickUpItem();

                // 3. Если предмет не взяли, пытаемся взять фигуру (3 комната)
                if (heldItem == null)
                {
                    TryPickUpShape();
                }
            }
            else
            {
                DropItem(); // Сброс предмета из 2 комнаты
            }
        }
    }

    // --- ЛОГИКА 2 КОМНАТЫ (ВЕСЫ И ПРЕДМЕТЫ) ---

    private ScalesManager FindScalesNearby()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, 2.5f);
        foreach (var hitCollider in hitColliders)
        {
            ScalesManager scales = hitCollider.GetComponentInParent<ScalesManager>();
            if (scales != null) return scales;
        }
        return null;
    }

    void TryPickUpItem()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactRange, itemLayer);

        WeightItem closestItem = null;
        float minDistance = float.MaxValue;

        foreach (var hitCollider in hitColliders)
        {
            WeightItem item = hitCollider.GetComponent<WeightItem>();
            if (item != null)
            {
                float dist = Vector3.Distance(transform.position, item.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestItem = item;
                }
            }
        }

        if (closestItem != null)
        {
            PickUpSpecificItem(closestItem);
        }
    }

    public void PickUpSpecificItem(WeightItem item)
    {
        heldItem = item;
        heldItem.isHeld = true;

        Rigidbody rb = heldItem.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        heldItem.transform.SetParent(transform);
        heldItem.transform.localPosition = new Vector3(0, 1.5f, 1f);
        heldItem.transform.localRotation = Quaternion.identity;
    }

    void DropItem()
    {
        heldItem.transform.SetParent(heldItem.originalParent);
        heldItem.isHeld = false;

        ScalesManager scales = FindScalesNearby();

        if (scales != null)
        {
            scales.AddItemToScales(heldItem);
            heldItem = null;
        }
        else
        {
            heldItem.transform.position = heldItem.originalPosition;
            heldItem.transform.rotation = Quaternion.identity;
            heldItem = null;
        }
    }

    // --- ЛОГИКА 3 КОМНАТЫ (ФИГУРЫ) ---

    void TryPickUpShape()
    {
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactRange, itemLayer);

        PuzzleShape closestShape = null;
        float minDistance = float.MaxValue;

        foreach (var hitCollider in hitColliders)
        {
            PuzzleShape shape = hitCollider.GetComponentInParent<PuzzleShape>();
            if (shape != null && !shape.isPlaced) // Берем только те, что еще не на поле
            {
                float dist = Vector3.Distance(transform.position, shape.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestShape = shape;
                }
            }
        }

        if (closestShape != null)
        {
            PickUpShape(closestShape);
        }
    }

    void PickUpShape(PuzzleShape shape)
    {
        heldShape = shape;
        heldShape.isHeld = true;

        Rigidbody rb = heldShape.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        heldShape.transform.SetParent(transform);

        // Немного поднимаем фигуру перед игроком, чтобы она не врезалась в пол
        heldShape.transform.localPosition = new Vector3(0, 1.5f, 1f);
        heldShape.transform.localRotation = Quaternion.identity;
    }

    //void DropShape()
    //{
    //    // Пытаемся найти сетку (PuzzleGrid) под курсором или рядом
    //    Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
    //    PuzzleGrid grid = FindObjectOfType<PuzzleGrid>();

    //    // Сначала проверяем, смотрим ли мы на сетку (gridLayer)
    //    if (Physics.Raycast(ray, out RaycastHit hit, interactRange, gridLayer))
    //    {
    //        GridSlot slot = hit.collider.GetComponentInParent<GridSlot>();
    //        if (slot != null && grid != null)
    //        {
    //            // Пытаемся поставить фигуру
    //            if (grid.TryPlaceShape(slot, heldShape))
    //            {
    //                heldShape.transform.SetParent(grid.transform);
    //                heldShape.isHeld = false;
    //                heldShape.isPlaced = true;
    //                heldShape = null;
    //                return;
    //            }
    //        }
    //    }

    //    // Если не попали на сетку — возвращаем в исходный ящик
    //    heldShape.transform.SetParent(heldShape.originalParent);
    //    heldShape.transform.position = heldShape.originalPosition;
    //    heldShape.transform.rotation = Quaternion.identity;
    //    heldShape.isHeld = false;

    //    Rigidbody rb = heldShape.GetComponent<Rigidbody>();
    //    if (rb != null) rb.isKinematic = false;

    //    heldShape = null;
    //}

    void DropShape()
    {
        PuzzleGrid grid = FindObjectOfType<PuzzleGrid>();

        // Ищем все плитки в радиусе 3 метров от игрока
        Collider[] hitColliders = Physics.OverlapSphere(transform.position, interactRange, gridLayer);

        GridSlot closestSlot = null;
        float minDistance = float.MaxValue;

        // Находим ближайшую ПУСТУЮ плитку
        foreach (var hit in hitColliders)
        {
            GridSlot slot = hit.GetComponentInParent<GridSlot>();
            if (slot != null && !slot.isOccupied) // Если плитка свободна
            {
                float dist = Vector3.Distance(transform.position, slot.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    closestSlot = slot;
                }
            }
        }

        // Если нашли подходящую плитку — ставим фигуру
        if (closestSlot != null && grid != null)
        {
            if (grid.TryPlaceShape(closestSlot, heldShape))
            {
                heldShape.transform.SetParent(grid.transform);
                heldShape.isHeld = false;
                heldShape.isPlaced = true;
                heldShape = null;
                return;
            }
        }

        // Если не нашли свободную плитку — возвращаем в ящик
        heldShape.transform.SetParent(heldShape.originalParent);
        heldShape.transform.position = heldShape.originalPosition;
        heldShape.transform.rotation = Quaternion.identity;
        heldShape.isHeld = false;

        Rigidbody rb = heldShape.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = false;

        heldShape = null;
    }
}