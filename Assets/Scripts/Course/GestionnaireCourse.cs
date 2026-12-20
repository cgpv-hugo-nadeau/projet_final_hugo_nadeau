using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GestionnaireCourse : MonoBehaviour
{
    [SerializeField, Tooltip("Le PlayerInput qui gère les actions du personnages")]
    private PlayerInput controles;

    [SerializeField, Tooltip("Le script de déplacement du joueur")]
    private DeplacementJoueur joueur;

    public event Action<EtatCourse> EtatChange;
    public event Action<ParametresDifficulte> DifficulteChoisie;
    public event Action<DonneesChemin> CheckpointAtteint;

    public EtatCourse Etat { get; private set; }
    public ParametresDifficulte Difficulte { get; private set; }
    public float TempsEcoule { get; private set; }
    public bool ChoixEffectue { get; private set; }
    public bool ArriveeAtteinte { get; private set; }
    public bool PauseDemandee { get; private set; }

    private void Awake()
    {
        Etat = new EtatChoixDifficulte();
    }

    private void Start()
    {
        controles.actions.FindAction("Joueur/Pause").performed += DemanderPause;
        controles.actions.FindAction("Joueur/Recommencer").performed += DemanderRecommencer;

        Etat.OnEntrer(this);
        EtatChange?.Invoke(Etat);
    }

    private void Update()
    {
        EtatCourse prochainEtat = Etat.OnExecuter(this);
        if (prochainEtat != Etat)
        {
            Etat.OnSortir(this);
            Etat = prochainEtat;
            PauseDemandee = false;
            Etat.OnEntrer(this);
            EtatChange?.Invoke(Etat);
        }
    }

    private void OnDestroy()
    {
        Time.timeScale = 1.0f;

        if (controles == null || controles.actions == null)
            return;

        controles.actions.FindAction("Joueur/Pause").performed -= DemanderPause;
        controles.actions.FindAction("Joueur/Recommencer").performed -= DemanderRecommencer;
    }

    public void ActiverJoueur(bool actif)
    {
        joueur.Activer(actif);
    }

    public void AvancerChrono(float temps)
    {
        TempsEcoule += temps;
    }

    public void ChoisirDifficulte(ParametresDifficulte difficulte)
    {
        Difficulte = difficulte;
        ChoixEffectue = true;
        DifficulteChoisie?.Invoke(difficulte);
    }

    private void DemanderPause(InputAction.CallbackContext contexte)
    {
        PauseDemandee = true;
    }

    public void Reprendre()
    {
        PauseDemandee = true;
    }

    private void DemanderRecommencer(InputAction.CallbackContext contexte)
    {
        Recommencer();
    }

    public void Recommencer()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void AtteindreCheckpoint(DonneesChemin chemin)
    {
        CheckpointAtteint?.Invoke(chemin);
    }
    public void Terminer()
    {
        ArriveeAtteinte = true;
    }
}
