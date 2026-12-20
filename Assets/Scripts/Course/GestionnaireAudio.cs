using UnityEngine;

public class GestionnaireAudio : MonoBehaviour
{
    [SerializeField, Tooltip("Source qui joue les effets sonores")]
    private AudioSource sourceEffets;

    [Header("Effets sonores")]
    [SerializeField, Tooltip("Son du départ, joué après le choix de la difficulté")]
    private AudioClip sonDepart;

    [SerializeField, Tooltip("Son du saut")]
    private AudioClip sonSaut;

    [SerializeField, Tooltip("Son quand le joueur tombe dans le vide")]
    private AudioClip sonChute;

    [SerializeField, Tooltip("Son d'un checkpoint atteint")]
    private AudioClip sonCheckpoint;

    [SerializeField, Tooltip("Son de l'arrivée")]
    private AudioClip sonArrivee;

    [SerializeField, Tooltip("Son des boutons")]
    private AudioClip sonClic;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le gestionnaire de la course")]
    private GestionnaireCourse gestionnaire;

    [SerializeField, Tooltip("Le script de déplacement du joueur")]
    private DeplacementJoueur joueur;

    private void Start()
    {
        joueur.Saute += JouerSaut;
        joueur.Reapparu += JouerChute;
        gestionnaire.DifficulteChoisie += JouerDepart;
        gestionnaire.CheckpointAtteint += JouerCheckpoint;
        gestionnaire.EtatChange += JouerArrivee;
    }

    private void OnDestroy()
    {
        if (joueur != null)
        {
            joueur.Saute -= JouerSaut;
            joueur.Reapparu -= JouerChute;
        }
        if (gestionnaire != null)
        {
            gestionnaire.DifficulteChoisie -= JouerDepart;
            gestionnaire.CheckpointAtteint -= JouerCheckpoint;
            gestionnaire.EtatChange -= JouerArrivee;
        }
    }

    private void JouerDepart(ParametresDifficulte difficulte)
    {
        sourceEffets.PlayOneShot(sonDepart);
    }

    private void JouerSaut()
    {
        sourceEffets.PlayOneShot(sonSaut);
    }

    private void JouerChute()
    {
        sourceEffets.PlayOneShot(sonChute);
    }

    private void JouerCheckpoint(DonneesChemin chemin)
    {
        sourceEffets.PlayOneShot(sonCheckpoint);
    }

    private void JouerArrivee(EtatCourse etat)
    {
        if (etat is EtatTerminee)
        {
            sourceEffets.PlayOneShot(sonArrivee);
        }
    }

    public void JouerClic()
    {
        sourceEffets.PlayOneShot(sonClic);
    }
}
