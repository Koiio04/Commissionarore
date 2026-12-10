using UnityEngine;

namespace SimulatoreElevatore.VR
{
    [DisallowMultipleComponent]
    public class ElevatoreVerticaleVRController : MonoBehaviour
    {
        [Header("Riferimenti Carrello & Animazione")]
        [Tooltip("Parte mobile che sale e scende (es. piattaforma o forche del carrello elevatore).")]
        [SerializeField] private Transform parteMobileTransform;

        [Tooltip("Rigidbody opzionale sulla parte mobile (consigliato Is Kinematic = true per spostare i carichi in fisica).")]
        [SerializeField] private Rigidbody parteMobileRigidbody;

        [Tooltip("Animator denominato o assegnato per gestire le animazioni (es. ElevatoreAnim).")]
        [SerializeField] private Animator elevatoreAnim;

        [Header("Limiti e Velocita (Metri / Sec)")]
        [SerializeField] private float quotaMinimaLocale = 0.05f;
        [SerializeField] private float quotaMassimaLocale = 2.50f;
        [SerializeField] private float velocitaSalita = 0.65f;
        [SerializeField] private float velocitaDiscesa = 0.75f;

        [Header("Comando VR")]
        [Tooltip("Valore continuo da -1 (verso il basso) a +1 (verso l'alto).")]
        [Range(-1f, 1f)]
        [SerializeField] private float comandoDirezione;

        [Tooltip("Permette test rapidi in Editor con frecce Su/Giù o W/S quando non c'è un comando VR attivo.")]
        [SerializeField] private bool abilitaTestTastieraEditor = true;

        [Header("Parametri Animator (ElevatoreAnim)")]
        [SerializeField] private string quotaNormalizzataParam = "QuotaNormalizzata";
        [SerializeField] private string inMovimentoParam = "InMovimento";
        [SerializeField] private string direzioneVerticaleParam = "DirezioneVerticale";
        [SerializeField] private string fineCorsaAltoTrigger = "FineCorsaAlto";
        [SerializeField] private string fineCorsaBassoTrigger = "FineCorsaBasso";
        [SerializeField] private string interazioneTrigger = "Interazione";

        private float quotaCorrenteLocale;
        private bool eraInAlto;
        private bool eraInBasso;
        private bool tieniSu;
        private bool tieniGiu;

        private int quotaNormalizzataHash;
        private int inMovimentoHash;
        private int direzioneVerticaleHash;
        private int fineCorsaAltoHash;
        private int fineCorsaBassoHash;
        private int interazioneHash;

        public float QuotaNormalizzata => Mathf.Approximately(quotaMassimaLocale, quotaMinimaLocale)
            ? 0f
            : Mathf.InverseLerp(quotaMinimaLocale, quotaMassimaLocale, quotaCorrenteLocale);

        private void Awake()
        {
            if (parteMobileTransform == null)
            {
                parteMobileTransform = transform;
            }

            if (parteMobileRigidbody == null)
            {
                parteMobileRigidbody = parteMobileTransform.GetComponent<Rigidbody>();
            }

            if (elevatoreAnim == null)
            {
                Animator[] animators = GetComponentsInChildren<Animator>(true);
                foreach (Animator anim in animators)
                {
                    if (anim.gameObject.name == "ElevatoreAnim")
                    {
                        elevatoreAnim = anim;
                        break;
                    }
                }
            }

            quotaCorrenteLocale = Mathf.Clamp(parteMobileTransform.localPosition.y, quotaMinimaLocale, quotaMassimaLocale);
            ImpostaQuotaY(quotaCorrenteLocale, istantaneo: true);

            eraInAlto = Mathf.Approximately(quotaCorrenteLocale, quotaMassimaLocale);
            eraInBasso = Mathf.Approximately(quotaCorrenteLocale, quotaMinimaLocale);

            CacheParametriAnimator();
        }

        private void CacheParametriAnimator()
        {
            quotaNormalizzataHash = Animator.StringToHash(quotaNormalizzataParam);
            inMovimentoHash = Animator.StringToHash(inMovimentoParam);
            direzioneVerticaleHash = Animator.StringToHash(direzioneVerticaleParam);
            fineCorsaAltoHash = Animator.StringToHash(fineCorsaAltoTrigger);
            fineCorsaBassoHash = Animator.StringToHash(fineCorsaBassoTrigger);
            interazioneHash = Animator.StringToHash(interazioneTrigger);
        }

        private void FixedUpdate()
        {
            float direzione = LeggiDirezione();

            bool staMuovendo = false;
            if (Mathf.Abs(direzione) > 0.01f)
            {
                float velocita = direzione > 0f ? velocitaSalita : velocitaDiscesa;
                float prossimaY = quotaCorrenteLocale + direzione * velocita * Time.fixedDeltaTime;
                float quotaLimitata = Mathf.Clamp(prossimaY, quotaMinimaLocale, quotaMassimaLocale);

                staMuovendo = !Mathf.Approximately(quotaLimitata, quotaCorrenteLocale);
                quotaCorrenteLocale = quotaLimitata;

                ImpostaQuotaY(quotaCorrenteLocale, istantaneo: false);
            }

            ControllaFineCorsa();
            AggiornaAnimator(staMuovendo, staMuovendo ? Mathf.Sign(direzione) : 0f);
        }

        private float LeggiDirezione()
        {
            float dir = comandoDirezione;

            if (tieniSu)
            {
                dir = 1f;
            }
            else if (tieniGiu)
            {
                dir = -1f;
            }

#if UNITY_EDITOR
            if (abilitaTestTastieraEditor && Mathf.Approximately(dir, 0f))
            {
                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                {
                    dir = 1f;
                }
                else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                {
                    dir = -1f;
                }
            }
#endif

            return Mathf.Clamp(dir, -1f, 1f);
        }

        private void ImpostaQuotaY(float targetY, bool istantaneo)
        {
            Vector3 posLocale = parteMobileTransform.localPosition;
            posLocale.y = targetY;

            if (!istantaneo && parteMobileRigidbody != null && parteMobileRigidbody.isKinematic)
            {
                Vector3 targetMondo = parteMobileTransform.parent != null
                    ? parteMobileTransform.parent.TransformPoint(posLocale)
                    : posLocale;
                parteMobileRigidbody.MovePosition(targetMondo);
            }
            else
            {
                parteMobileTransform.localPosition = posLocale;
            }
        }

        private void ControllaFineCorsa()
        {
            bool inAlto = quotaCorrenteLocale >= quotaMassimaLocale - 0.001f;
            bool inBasso = quotaCorrenteLocale <= quotaMinimaLocale + 0.001f;

            if (inAlto && !eraInAlto)
            {
                AttivaTriggerAnimator(fineCorsaAltoHash);
            }

            if (inBasso && !eraInBasso)
            {
                AttivaTriggerAnimator(fineCorsaBassoHash);
            }

            eraInAlto = inAlto;
            eraInBasso = inBasso;
        }

        private void AggiornaAnimator(bool inMovimento, float direzioneAttuale)
        {
            if (elevatoreAnim == null) return;

            elevatoreAnim.SetFloat(quotaNormalizzataHash, QuotaNormalizzata);
            elevatoreAnim.SetBool(inMovimentoHash, inMovimento);
            elevatoreAnim.SetFloat(direzioneVerticaleHash, direzioneAttuale);
        }

        private void AttivaTriggerAnimator(int hash)
        {
            if (elevatoreAnim != null && hash != 0)
            {
                elevatoreAnim.SetTrigger(hash);
            }
        }

        // =====================================================================
        // METODI PUBBLICI PER BUILDING BLOCKS VR (Poke / Ray / Grab / Eventi)
        // =====================================================================

        /// <summary>
        /// Da collegare all'evento di inizio interazione VR per far partire un'animazione su ElevatoreAnim.
        /// </summary>
        public void AvviaInterazioneVR()
        {
            AttivaTriggerAnimator(interazioneHash);
        }

        /// <summary>
        /// Mantiene la salita finché l'interazione VR (es. Poke o Select) resta attiva.
        /// </summary>
        public void ImpostaSalitaAttiva(bool attiva)
        {
            tieniSu = attiva;
            if (attiva)
            {
                tieniGiu = false;
                AttivaTriggerAnimator(interazioneHash);
            }
        }

        /// <summary>
        /// Mantiene la discesa finché l'interazione VR (es. Poke o Select) resta attiva.
        /// </summary>
        public void ImpostaDiscesaAttiva(bool attiva)
        {
            tieniGiu = attiva;
            if (attiva)
            {
                tieniSu = false;
                AttivaTriggerAnimator(interazioneHash);
            }
        }

        /// <summary>
        /// Imposta una direzione continua da -1 (giù) a +1 (su), ad esempio da un controllo analogico VR.
        /// </summary>
        public void ImpostaDirezioneContinua(float valore)
        {
            comandoDirezione = Mathf.Clamp(valore, -1f, 1f);
        }

        /// <summary>
        /// Ferma il movimento verticale quando il giocatore rilascia il comando VR.
        /// </summary>
        public void FermaMovimento()
        {
            comandoDirezione = 0f;
            tieniSu = false;
            tieniGiu = false;
        }
    }
}