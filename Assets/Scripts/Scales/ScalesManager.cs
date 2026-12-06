using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class ScalesManager : MonoBehaviour
{
    public TextMeshPro weightDisplay;
    public Transform leftBowl;
    public Transform rightBowl;

    // Ссылка на игрока, чтобы возвращать предметы в руки
    public PlayerInteractor playerInteractor;

    private List<WeightItem> itemsOnScales = new List<WeightItem>();

    public void AddItemToScales(WeightItem item)
    {
        if (itemsOnScales.Count >= 2)
        {
            Debug.Log("На весах уже 2 предмета! Снимите их.");
            return;
        }

        foreach (var i in itemsOnScales)
        {
            if (i.itemType == item.itemType)
            {
                Debug.Log("Нельзя взвешивать два предмета одного типа!");
                return;
            }
        }

        itemsOnScales.Add(item);
        item.transform.SetParent(transform);

        if (itemsOnScales.Count == 1)
        {
            if (leftBowl != null) item.transform.position = leftBowl.position + new Vector3(0, 0.5f, 0);
        }
        else if (itemsOnScales.Count == 2)
        {
            if (rightBowl != null) item.transform.position = rightBowl.position + new Vector3(0, 0.5f, 0);
        }

        UpdateWeightDisplay();
    }

    private void UpdateWeightDisplay()
    {
        if (itemsOnScales.Count == 2)
        {
            int totalWeight = itemsOnScales[0].trueWeight + itemsOnScales[1].trueWeight;
            if (weightDisplay != null) weightDisplay.text = $"Вес: {totalWeight}";
        }
        else if (itemsOnScales.Count == 1)
        {
            if (weightDisplay != null) weightDisplay.text = "Вес: ? (Нужно 2)";
        }
        else
        {
            if (weightDisplay != null) weightDisplay.text = "Вес: 0";
        }
    }

    // ВЫЗЫВАЕТСЯ ИГРОКОМ, ЧТОБЫ ЗАБРАТЬ ПРЕДМЕТЫ
    public void TakeItemsFromScales()
    {
        if (itemsOnScales.Count == 0) return;

        // Берем первый предмет
        WeightItem itemToTake = itemsOnScales[0];

        // Убираем его из списка весов
        itemsOnScales.Remove(itemToTake);

        // Обновляем текст
        UpdateWeightDisplay();

        // Отдаем предмет игроку
        if (playerInteractor != null)
        {
            playerInteractor.PickUpSpecificItem(itemToTake);
        }
    }
}