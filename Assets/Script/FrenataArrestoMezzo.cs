using UnityEngine;
using UnityEngine.Events;

public class FrenataArrestoMezzo : MonoBehaviour
{
    [Header("Riferimenti del mezzo")]
    [Tooltip("Rigidbody principale del muletto / mezzo")]
    [SerializeField] private Rigidbody rbMezzo;

    [Tooltip("Componenti da disabilitare durante/dopo l'arresto (es. script di guida/accelerazione)")]
    [SerializeField] private Behaviour[] componentiMovimentoDaBloccare;

    [Header("Parametri frenata d'arresto")]
    [Tooltip("Se true, azzera immediatamente velocità lineare e angolare; se false, applica una decelerazione rapida")]
    [SerializeField] private bool arrestoIstantaneo = true;

    [Tooltip("Fattore di decelerazione se arrestoIstantaneo è false")]
    [SerializeField] private float forzaDecelerazione = 25f;

    [Header("Eventi e feedback")]
    [Tooltip("Invocato quando scatta la frenata d'arresto (es. luci stop, allarme acustico, UI)")]
    public UnityEvent onFrenataArrestoAttivata;

    private bool _inFrenata;

    private void Awake()
    {
        if (rbMezzo == null)
        {
            rbMezzo = GetComponentInParent<Rigidbody>();
        }
    }

    private void FixedUpdate()
    {
        if (!_inFrenata || rbMezzo == null || arrestoIstantaneo)
        {
            return;
        }

        // Decelera rapidamente verso zero
        rbMezzo.linearVelocity = Vector3.MoveTowards(
            rbMezzo.linearVelocity,
            Vector3.zero,
            forzaDecelerazione * Time.fixedDeltaTime
        );

        rbMezzo.angularVelocity = Vector3.MoveTowards(
            rbMezzo.angularVelocity,
            Vector3.zero,
            forzaDecelerazione * Time.fixedDeltaTime
        );

        if (rbMezzo.linearVelocity.sqrMagnitude < 0.001f && rbMezzo.angularVelocity.sqrMagnitude < 0.001f)
        {
            AzzeraVelocita();
            _inFrenata = false;
        }
    }

    /// <summary>
    /// Chiama questo metodo quando viene premuto il "Cube rosso" (o da un evento XR / UI / Input).
    /// </summary>
    public void EseguiFrenataArresto()
    {
        BloccaComponentiMovimento();

        if (rbMezzo != null)
        {
            if (arrestoIstantaneo)
            {
                AzzeraVelocita();
                _inFrenata = false;
            }
            else
            {
                _inFrenata = true;
            }
        }

        onFrenataArrestoAttivata?.Invoke();
        Debug.Log("FRENATA D'ARRESTO ATTIVATA");
    }

    /// <summary>
    /// Riabilita i componenti di movimento se vuoi far ripartire il mezzo in seguito.
    /// </summary>
    public void SbloccaMovimento()
    {
        _inFrenata = false;

        if (componentiMovimentoDaBloccare == null)
        {
            return;
        }

        foreach (Behaviour comp in componentiMovimentoDaBloccare)
        {
            if (comp != null)
            {
                comp.enabled = true;
            }
        }
    }

    private void BloccaComponentiMovimento()
    {
        if (componentiMovimentoDaBloccare == null)
        {
            return;
        }

        foreach (Behaviour comp in componentiMovimentoDaBloccare)
        {
            if (comp != null)
            {
                comp.enabled = false;
            }
        }
    }

    private void AzzeraVelocita()
    {
        if (rbMezzo == null)
        {
            return;
        }

        rbMezzo.linearVelocity = Vector3.zero;
        rbMezzo.angularVelocity = Vector3.zero;
    }
}