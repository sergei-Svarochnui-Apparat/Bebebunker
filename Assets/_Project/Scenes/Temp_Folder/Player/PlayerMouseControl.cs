using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMouseControl : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;

    private float _mouseSensitivity;
    private float _xRotationAngle;
    private float _yRotationAngle;

    public void Start()
    {
        _mouseSensitivity = PlayerData.MouseSensitivity * 5;
        PlayerData.OnMouseSensitivityAmount += ChangeMouseSensitivity;
        HideCursor();
    }

    public void Look(InputAction.CallbackContext lookInput)
    {
        var look = lookInput.ReadValue<Vector2>();

        _xRotationAngle += look.x * (_mouseSensitivity * Time.deltaTime);
        _yRotationAngle -= look.y * (_mouseSensitivity * Time.deltaTime);

        _yRotationAngle = Mathf.Clamp(_yRotationAngle, -90f, 90f);

        playerCamera.transform.localEulerAngles = new Vector3(_yRotationAngle, 0f, 0f);
        transform.localEulerAngles = new Vector3(0, _xRotationAngle, 0);
    }

    public void ShowCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void HideCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void ChangeMouseSensitivity(float mouseSensitivity)
    {
        _mouseSensitivity = mouseSensitivity * 5;
    }

    private void OnDestroy()
    {
        PlayerData.OnMouseSensitivityAmount -= ChangeMouseSensitivity;
    }

}
