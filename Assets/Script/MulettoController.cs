using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class MulettoController : MonoBehaviour
{
    [Header("Input Meta Quest 3")]
    [Tooltip("Collega qui l'InputActionReference associata al pulsante A del controller destro")]
    [SerializeField] private InputActionReference pulsanteAAction;

    [Header("Componenti del muletto")]
    [Tooltip("Oggetti da attivare/disattivare (es. luci, fari, effetti, UI)")]
    [SerializeField] private GameObject[] oggettiDaAttivare;

    [Tooltip("Componenti da abilitare/disabilitare (es. script di guida, audio motore)")]
    [SerializeField] private Behaviour[] componentiDaAbilitare;

    [Header("Stato ed eventi")]
    [SerializeField] private bool statoInizialeAcceso = false;
    public UnityEvent<bool> onStatoCambiato;

    private bool _eAcceso;

    public bool EAccesso => _eAcceso;

    private void Awake()
    {
        ApplicaStato(statoInizialeAcceso, invocaEvento: false);
    }

    private void OnEnable()
    {
        if (pulsanteAAction != null && pulsanteAAction.action != null)
        {
            pulsanteAAction.action.Enable();
            pulsanteAAction.action.performed += OnPulsanteAPremuto;
        }
    }

    private void OnDisable()
    {
        if (pulsanteAAction != null && pulsanteAAction.action != null)
        {
            pulsanteAAction.action.performed -= OnPulsanteAPremuto;
        }
    }

    private void OnPulsanteAPremuto(InputAction.CallbackContext context)
    {
        ToggleMuletto();
    }

    public void ToggleMuletto()
    {
        ApplicaStato(!_eAcceso, invocaEvento: true);
    }

    public void ImpostaStato(bool accendi)
    {
        ApplicaStato(accendi, invocaEvento: true);
    }

    private void ApplicaStato(bool nuovoStato, bool invocaEvento)
    {
        _eAcceso = nuovoStato;

        if (oggettiDaAttivare != null)
        {
            foreach (GameObject obj in oggettiDaAttivare)
            {
                if (obj != null)
                {
                    obj.SetActive(_eAcceso);
                }
            }
        }

        if (componentiDaAbilitare != null)
        {
            foreach (Behaviour comp in componentiDaAbilitare)
            {
                if (comp != null)
                {
                    comp.enabled = _eAcceso;
                }
            }
        }

        if (invocaEvento)
        {
            onStatoCambiato?.Invoke(_eAcceso);
        }

        Debug.Log($"Muletto {(_eAcceso ? "ACCESO" : "SPENTO")}");
    }
}