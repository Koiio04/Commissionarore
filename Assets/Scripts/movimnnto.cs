using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class movimnnto : MonoBehaviour
{
    [SerializeField] private float velocita = 6f;

    private Rigidbody rb;
    private Vector3 direzione;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; // evita che l'oggetto rotoli
    }

   void Update()
{
    if (Keyboard.current == null) return;

    float x = 0f;
    float z = 0f;

    if (Keyboard.current.aKey.isPressed) x -= 1f;
    if (Keyboard.current.dKey.isPressed) x += 1f;
    if (Keyboard.current.wKey.isPressed) z += 1f;
    if (Keyboard.current.sKey.isPressed) z -= 1f;

    direzione = (transform.right * x + transform.forward * z).normalized;
}

    void FixedUpdate()
    {
        // Unity 6: linearVelocity. Se usi una versione piu' vecchia, scrivi rb.velocity
        Vector3 v = rb.linearVelocity;
        v.x = direzione.x * velocita;
        v.z = direzione.z * velocita;
        rb.linearVelocity = v; // la Y resta intatta, quindi la gravita' funziona
    }
}
