using UnityEngine;

public abstract class ObstacleAnime : MonoBehaviour
{
    [Header("Paramètres de l'animation")]
    [SerializeField, Range(0.0f, 1.0f), Tooltip("Décalage des animations")]
    private float decalage;

    [SerializeField, Tooltip("Vitesse par rapport normal (négatif = sens inverse)")]
    private float vitesseRelative = 1.0f;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le gestionnaire de la course (pour la difficulté)")]
    protected GestionnaireCourse gestionnaire;

    [SerializeField, Tooltip("L'Animator qui bouge l'obstacle (si vide : celui de cet objet)")]
    private Animator animateur;

    private void Start()
    {
        if (animateur == null)
        {
            animateur = GetComponent<Animator>();
        }

        animateur.SetFloat("Decalage", decalage);
        gestionnaire.DifficulteChoisie += AppliquerDifficulte;
    }

    private void OnDestroy()
    {
        if (gestionnaire != null)
        {
            gestionnaire.DifficulteChoisie -= AppliquerDifficulte;
        }
    }

    private void AppliquerDifficulte(ParametresDifficulte difficulte)
    {
        animateur.SetFloat("Vitesse", vitesseRelative * difficulte.VitesseObstacles);
    }
}
