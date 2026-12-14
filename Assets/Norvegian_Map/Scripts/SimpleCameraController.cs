using UnityEngine;

public class SimpleCameraController : MonoBehaviour
{
    [Header("Настройки перемещения")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float shiftMultiplier = 2f; // Ускорение при Shift

    [Header("Настройки мыши")]
    [SerializeField] private float lookSensitivity = 2f;

    private float rotationX = 0f;
    private float rotationY = 0f;

    private void Start()
    {
        // Запоминаем текущий угол поворота камеры
        Vector3 angles = transform.eulerAngles;
        rotationX = angles.x;
        rotationY = angles.y;
    }

    private void Update()
    {
        // --- 1. Поворот мышью при зажатой ПКМ ---
        if (Input.GetMouseButton(1))
        {
            // Скрываем и фиксируем курсор при вращении
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            rotationY += Input.GetAxis("Mouse X") * lookSensitivity;
            rotationX -= Input.GetAxis("Mouse Y") * lookSensitivity;
            rotationX = Mathf.Clamp(rotationX, -90f, 90f); // Ограничение взгляда вверх/вниз

            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
        else
        {
            // Возвращаем курсор, если ПКМ отпущена
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // --- 2. Перемещение WASD + Shift/Space/Ctrl ---
        float currentSpeed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= shiftMultiplier;
        }

        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S

        // Вектор направления относительно поворота камеры
        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;

        // Дополнительный подъем (Space) и спуск (LeftControl или E/Q)
        if (Input.GetKey(KeyCode.Space)) moveDirection += Vector3.up;
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.E)) moveDirection += Vector3.down;

        transform.position += moveDirection * currentSpeed * Time.deltaTime;
    }
}