using UnityEngine;

public class CameraFly : MonoBehaviour
{
    public float speed = 10;
    public float sensitivity = 30;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        movement = transform.TransformDirection(movement);
        movement *= speed;
        transform.position += movement * Time.deltaTime;

        Vector3 rot = transform.eulerAngles;
        rot.x -= Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;
        rot.y += Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        transform.eulerAngles = rot;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
