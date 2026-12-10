using UnityEngine;
using UnityEngine.InputSystem;
public class guardare : MonoBehaviour
{
    [SerializeField] private Transform telecamera;
    [SerializeField] private float sensibilita = 2f;

    private float rotazioneVerticale = 0f;
    private float rotazioneOrizzontale = 0f; 

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

   void Update()
{
    if (Mouse.current == null) return;

    Vector2 delta = Mouse.current.delta.ReadValue();
    float mouseX = delta.x * sensibilita * 0.1f;
    float mouseY = delta.y * sensibilita * 0.1f;

    transform.Rotate(0f, mouseX, 0f);

    rotazioneVerticale -= mouseY;
    rotazioneVerticale = Mathf.Clamp(rotazioneVerticale, -85f, 85f);
    telecamera.localRotation = Quaternion.Euler(rotazioneVerticale, 0f, 0f);
}
}