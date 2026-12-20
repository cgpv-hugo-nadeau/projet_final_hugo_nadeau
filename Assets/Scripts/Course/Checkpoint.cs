using UnityEngine;

[RequireComponent(typeof(BoxCollider), typeof(Animator))]
public class Checkpoint : MonoBehaviour
{
    [Header("Paramètres")]
    [SerializeField, Tooltip("Le chemin sur lequel est ce checkpoint")]
    private DonneesChemin chemin;

    [SerializeField, Tooltip("Hauteur du point de réapparition au-dessus du sol")]
    private float hauteurReapparition = 1.05f;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le gestionnaire de la course")]
    private GestionnaireCourse gestionnaire;

    private Animator animateur;
    private bool estActive;

    private void Awake()
    {
        animateur = GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!estActive && other.TryGetComponent(out DeplacementJoueur joueur))
        {
            estActive = true;
            animateur.SetTrigger("Activer");
            joueur.ChangerPointReapparition(transform.position + Vector3.up * hauteurReapparition);
            gestionnaire.AtteindreCheckpoint(chemin);
        }
    }
}
