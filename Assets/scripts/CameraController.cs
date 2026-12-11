using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 100f;
    [SerializeField] private float zoomSpeed = 10f;
    [SerializeField] private float rotationSpeed = 50f;

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
        {
            direction += Vector3.forward;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            direction += Vector3.back;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            direction += Vector3.left;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            direction += Vector3.right;
        }

        if (Keyboard.current.upArrowKey.isPressed)
        {
            transform.Rotate(-rotationSpeed * Time.deltaTime, 0, 0, Space.Self);
        }

        if (Keyboard.current.downArrowKey.isPressed)
        {
            transform.Rotate(+rotationSpeed * Time.deltaTime, 0, 0, Space.Self);
        }

        if (Keyboard.current.leftArrowKey.isPressed)
        {
            transform.Rotate(0, -rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            transform.Rotate(0, +rotationSpeed * Time.deltaTime, 0, Space.World);
        }

        transform.position += direction.normalized * moveSpeed * Time.deltaTime;

        transform.position += transform.forward * Mouse.current.scroll.ReadValue().y * zoomSpeed;
    }
}
