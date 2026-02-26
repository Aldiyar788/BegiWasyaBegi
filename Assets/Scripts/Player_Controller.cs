using UnityEngine;
using UnityEngine.InputSystem;

public class Player_Controller : MonoBehaviour
{
    public float moveSpeed = 5f; // сокорость движения игрока   
    public float mouseSensitivity = 2f; // чувствительность мыши
    public Transform playerBody; // ссылка на тело игрока

    private float verticalRotation = 0f; // текущий вертикальный поворот камеры
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // блокируем курсор в центре экрана
        Cursor.visible = false; // скрываем курсор
    }

    // Update is called once per frame
    void Update()
    {
        movePlayer();
        rotateCamera();
    }

    void movePlayer()
    {
        float moveX = Input.GetAxis("Horizontal"); // движение по оси X (A/D или стрелки влево/вправо)
        float moveZ = Input.GetAxis("Vertical"); // движение по оси Z (W/S или стрелки вверх/вниз)
        Vector3 move = transform.right * moveX + transform.forward * moveZ; // вычисляем направление движения
        transform.position += move * moveSpeed * Time.deltaTime; // перемещаем игрока
    }

    void rotateCamera()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity; // движение мыши по оси X
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity; // движение мыши по оси Y
        verticalRotation -= mouseY; // обновляем вертикальный поворот
        verticalRotation = Mathf.Clamp(verticalRotation, -90f, 90f); // ограничиваем вертикальный поворот
        transform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f); // применяем вертикальный поворот к камере
        playerBody.Rotate(Vector3.up * mouseX); // применляем горизонтальный поворот к телу игрока
    }
}