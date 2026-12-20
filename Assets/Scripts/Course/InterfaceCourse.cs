using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class InterfaceCourse : MonoBehaviour
{
    [SerializeField, Tooltip("Le gestionnaire de la course")]
    private GestionnaireCourse gestionnaire;

    [Header("HUD")]
    [SerializeField, Tooltip("Texte qui affiche le temps écoulé")]
    private Text texteChrono;

    [SerializeField, Tooltip("Texte qui affiche le chemin emprunté")]
    private Text texteChemin;

    [SerializeField, Tooltip("Le panneau d'aide")]
    private GameObject panneauAide;

    [Header("Panneaux")]
    [SerializeField, Tooltip("Panneau du choix de la difficulté")]
    private GameObject panneauDepart;

    [SerializeField, Tooltip("Panneau de pause")]
    private GameObject panneauPause;

    [SerializeField, Tooltip("Panneau d'arrivée")]
    private GameObject panneauArrivee;

    [SerializeField, Tooltip("Texte du temps final dans le panneau d'arrivée")]
    private Text texteTempsFinal;

    [Header("Panneau pause")]
    [SerializeField, Tooltip("Slider du volume")]
    private Slider sliderVolume;

    [SerializeField, Tooltip("Toggle qui affiche ou cache l'aide")]
    private Toggle toggleAide;

    [SerializeField, Tooltip("Le mixeur audio du jeu (paramètre exposé : VolumeGeneral)")]
    private AudioMixer mixeurAudio;

    private void Start()
    {
        gestionnaire.EtatChange += AfficherEtat;
        gestionnaire.CheckpointAtteint += AfficherChemin;

        ChangerVolume(sliderVolume.value);
        ChangerAffichageAide(toggleAide.isOn);
        AfficherEtat(gestionnaire.Etat);
    }

    private void Update()
    {
        texteChrono.text = $"{gestionnaire.TempsEcoule:F2}";
    }

    private void OnDestroy()
    {
        if (gestionnaire == null)
            return;

        gestionnaire.EtatChange -= AfficherEtat;
        gestionnaire.CheckpointAtteint -= AfficherChemin;
    }
    private void AfficherEtat(EtatCourse etat)
    {
        panneauDepart.SetActive(etat is EtatChoixDifficulte);
        panneauPause.SetActive(etat is EtatPause);
        panneauArrivee.SetActive(etat is EtatTerminee);

        if (etat is EtatTerminee)
        {
            texteTempsFinal.text = $"Temps : {gestionnaire.TempsEcoule:F2} s";
        }
    }

    private void AfficherChemin(DonneesChemin chemin)
    {
        texteChemin.text = $"Chemin : {chemin.NomAffiche}";
        texteChemin.color = chemin.Couleur;
    }

    public void ChangerVolume(float volume)
    {
        mixeurAudio.SetFloat("VolumeGeneral", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20.0f);
    }

    public void ChangerAffichageAide(bool afficher)
    {
        panneauAide.SetActive(afficher);
    }
}
