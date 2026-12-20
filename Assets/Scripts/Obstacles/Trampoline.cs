using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Trampoline : MonoBehaviour
{
    [Header("Paramètres")]
    [SerializeField, Tooltip("Vitesse verticale m/s")]
    private float vitesseLancement = 18.0f;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("L'Animator du trampoline")]
    private Animator animateur;

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out DeplacementJoueur joueur) && joueur.Propulser(vitesseLancement))
        {
            animateur.SetTrigger("Rebond");
        }
    }
}
