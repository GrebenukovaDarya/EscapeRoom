using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Angle")]
    [Tooltip("Угол наклона камеры вниз (в градусах). 45 = классический изометрический вид.")]
    [SerializeField] private float pitchAngle = 90f;
    [SerializeField] private float lookAtHeight = 1f;
    [SerializeField] private float distance = 11f;

    [Header("Follow")]
    [SerializeField] private float followSpeed = 10f;

    [Header("Rotation")]
    [Tooltip("Поворот камеры вокруг персонажа по горизонтали (в градусах). 0 = строго сзади.")]
    [SerializeField] private float yawAngle = 0f;

    [Tooltip("Должна ли камера вращаться вместе с игроком?")]
    [SerializeField] private bool rotateWithPlayer = true;

    private void LateUpdate()
    {
        if (target == null) return;

        // Точка, на которую смотрит камера
        Vector3 lookAtPoint = target.position + Vector3.up * lookAtHeight;

        // Вычисляем текущий угол Yaw (с учетом поворота игрока)
        float currentYaw = yawAngle;
        if (rotateWithPlayer)
        {
            currentYaw += target.eulerAngles.y;
        }

        // Смещение через сферические координаты с фиксированным углом
        float pitchRad = pitchAngle * Mathf.Deg2Rad;
        float yawRad = currentYaw * Mathf.Deg2Rad;

        // Горизонтальное расстояние и высота при заданном угле
        float horizontal = distance * Mathf.Cos(pitchRad);
        float vertical = distance * Mathf.Sin(pitchRad);

        // Направление "назад" от игрока с учётом yaw
        Vector3 backDir = new Vector3(
            -Mathf.Sin(yawRad),
            0f,
            -Mathf.Cos(yawRad)
        );

        Vector3 desiredPosition = lookAtPoint + backDir * horizontal + Vector3.up * vertical;

        // Плавное следование
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        // Позиция над игроком
        transform.LookAt(lookAtPoint);
    }

    public void SetTarget(Transform newTarget) => target = newTarget;

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (target == null) return;
        Vector3 lookAtPoint = target.position + Vector3.up * lookAtHeight;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(lookAtPoint, 0.3f);
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, lookAtPoint);
    }
#endif
}