using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    private void Start()
    {
        GameObject spawnPoint = GameObject.FindWithTag("SpawnPoint");

        if (spawnPoint != null)
        {
            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Телепортируем тело физики, а не просто Transform
                rb.position = spawnPoint.transform.position;
                rb.rotation = spawnPoint.transform.rotation;

                // Обнуляем скорости
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
            else
            {
                // Если Rigidbody нет, двигаем как обычно
                transform.position = spawnPoint.transform.position;
                transform.rotation = spawnPoint.transform.rotation;
            }
        }
    }
}