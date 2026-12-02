using UnityEngine;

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
        // Legge l'input a ogni frame
        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.A)) x -= 1f;
        if (Input.GetKey(KeyCode.D)) x += 1f;
        if (Input.GetKey(KeyCode.W)) z += 1f;
        if (Input.GetKey(KeyCode.S)) z -= 1f;

        direzione = new Vector3(x, 0f, z).normalized;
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
