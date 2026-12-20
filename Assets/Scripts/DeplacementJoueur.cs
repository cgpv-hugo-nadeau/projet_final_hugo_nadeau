using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(Animator))]
public class DeplacementJoueur : MonoBehaviour
{
    [Header("Paramètres du déplacement")]
    [SerializeField, Tooltip("Vitesse au sol en m/s")]
    private float vitesseDeplacement = 8.0f;

    [SerializeField, Tooltip("Vitesse de rotation en degrés/s")]
    private float vitesseRotation = 150.0f;

    [SerializeField, Tooltip("Impulsion verticale du saut")]
    private float forceSaut = 9.0f;

    [SerializeField, Tooltip("Gravité appliquée au joueur en m/s²")]
    private float gravite = -25.0f;

    [SerializeField, Tooltip("Durée en s pendant laquelle le joueur repoussé ne contrôle plus sa vitesse")]
    private float dureeRepousse = 0.5f;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le PlayerInput qui gère les actions de la personne qui joue")]
    private PlayerInput controles;

    public event Action Saute;
    public event Action Reapparu;

    private Rigidbody corps;
    private Animator animateur;
    private Vector2 deplacement;
    private bool estAuSol;
    private bool estRepousse;
    private Vector3 pointReapparition;

    private Transform plateforme;
    private Vector3 positionPlateforme;

    private void Awake()
    {
        corps = GetComponent<Rigidbody>();
        animateur = GetComponent<Animator>();
        pointReapparition = transform.position;
    }

    private void Start()
    {
        controles.actions.FindAction("Joueur/Deplacer").performed += Deplacer;
        controles.actions.FindAction("Joueur/Deplacer").canceled += Deplacer;
        controles.actions.FindAction("Joueur/Sauter").performed += Sauter;
    }

    private void OnDestroy()
    {
        if (controles == null || controles.actions == null)
            return;

        controles.actions.FindAction("Joueur/Deplacer").performed -= Deplacer;
        controles.actions.FindAction("Joueur/Deplacer").canceled -= Deplacer;
        controles.actions.FindAction("Joueur/Sauter").performed -= Sauter;
    }

    private void FixedUpdate()
    {
        corps.MoveRotation(corps.rotation * Quaternion.Euler(0.0f, deplacement.x * vitesseRotation * Time.fixedDeltaTime, 0.0f));
        Vector3 vitesse = corps.rotation * Vector3.forward * deplacement.y * vitesseDeplacement;

        if (plateforme != null)
        {
            vitesse += (plateforme.position - positionPlateforme) / Time.fixedDeltaTime;
            positionPlateforme = plateforme.position;
        }

        if (!estRepousse)
        {
            corps.linearVelocity = new Vector3(vitesse.x, corps.linearVelocity.y, vitesse.z);
        }

        corps.AddForce(Vector3.up * gravite, ForceMode.Acceleration);

        animateur.SetFloat("Vitesse", Mathf.Abs(deplacement.y) * vitesseDeplacement);
        animateur.SetBool("AuSol", estAuSol);
        estAuSol = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        PlateformeFragile plateformeFragile = collision.gameObject.GetComponentInParent<PlateformeFragile>();
        if (plateformeFragile != null)
        {
            plateformeFragile.Toucher();
        }

        if (collision.gameObject.GetComponentInParent<PlateformeMobile>() != null)
        {
            plateforme = collision.transform;
            positionPlateforme = plateforme.position;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.GetContact(0).normal.y > 0.5f)
        {
            estAuSol = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.transform == plateforme)
        {
            plateforme = null;
        }
    }

    public void Activer(bool actif)
    {
        enabled = actif;
        corps.isKinematic = !actif;
        animateur.SetFloat("Vitesse", 0.0f);
    }

    private void Deplacer(InputAction.CallbackContext contexte)
    {
        deplacement = contexte.ReadValue<Vector2>();
    }

    private void Sauter(InputAction.CallbackContext contexte)
    {
        if (!enabled || !estAuSol || estRepousse || Time.timeScale == 0.0f || corps.linearVelocity.y > 1.0f)
            return;

        corps.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
        estAuSol = false;
        Saute?.Invoke();
    }


    public void Repousser(Vector3 vitesseEjection)
    {
        if (enabled && !estRepousse)
        {
            StartCoroutine(EtreRepousse(vitesseEjection));
        }
    }

    private IEnumerator EtreRepousse(Vector3 vitesseEjection)
    {
        estRepousse = true;
        corps.linearVelocity = vitesseEjection;
        yield return new WaitForSeconds(dureeRepousse);
        estRepousse = false;
    }

    public bool Propulser(float vitesseMontee)
    {
        if (!enabled || corps.linearVelocity.y > 0.5f)
            return false;

        corps.linearVelocity = new Vector3(corps.linearVelocity.x, vitesseMontee, corps.linearVelocity.z);
        return true;
    }

    public void ChangerPointReapparition(Vector3 position)
    {
        pointReapparition = position;
    }

    public void Reapparaitre()
    {
        corps.position = pointReapparition;
        corps.linearVelocity = Vector3.zero;
        plateforme = null;
        Reapparu?.Invoke();
    }
}
