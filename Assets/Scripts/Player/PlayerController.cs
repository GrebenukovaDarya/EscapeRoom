using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Ground Check")]
    [SerializeField] private float groundDrag = 6f;
    [SerializeField] private float airDrag = 1f;

    private Rigidbody rb;
    private Vector3 moveDirection;
    private bool isGrounded;

    // —сылка на камеру, чтобы понимать, куда двигатьс€
    private Transform cameraTransform;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // јвтоматически находим главную камеру на сцене
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Update()
    {
        ReadInput();
        CheckGround();
        HandleDrag();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void ReadInput()
    {
        float h = Input.GetAxisRaw("Horizontal"); // A/D
        float v = Input.GetAxisRaw("Vertical");   // W/S

        if (cameraTransform != null)
        {
            // Ќаходим "вперед" и "вправо" относительно камеры
            Vector3 forward = cameraTransform.forward;
            Vector3 right = cameraTransform.right;

            // ”бираем наклон камеры по оси Y (чтобы камера, смотр€ща€ вниз, 
            // не заставл€ла игрока "вдавливатьс€" в землю)
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            // »тоговое направление движени€
            moveDirection = (forward * v + right * h).normalized;
        }
        else
        {
            // «апасной вариант (если камеру не нашли), управление по мировым ос€м
            moveDirection = new Vector3(h, 0f, v).normalized;
        }
    }

    private void CheckGround()
    {
        // ѕроста€ проверка через луч вниз
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.2f);
    }

    private void HandleDrag()
    {
        rb.linearDamping = isGrounded ? groundDrag : airDrag;
    }

    private void MovePlayer()
    {
        if (moveDirection.magnitude < 0.1f) return;

        // ƒвигаем физически
        Vector3 targetVelocity = moveDirection * moveSpeed;
        Vector3 velocityChange = targetVelocity - new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // ѕлавный поворот персонажа в сторону движени€
        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
    }
}