using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class LigneArrivee : MonoBehaviour
{
    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le gestionnaire de la course")]
    private GestionnaireCourse gestionnaire;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out DeplacementJoueur _))
        {
            gestionnaire.Terminer();
        }
    }
}
