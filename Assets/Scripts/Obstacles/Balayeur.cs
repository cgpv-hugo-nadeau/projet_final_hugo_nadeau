using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Balayeur : ObstacleAnime
{
    [Header("Paramètres d'éjection")]
    [SerializeField, Tooltip("Vitesse verticale donnée au joueur")]
    private float forceVerticale = 6.0f;

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out DeplacementJoueur joueur))
        {
            Vector3 direction = joueur.transform.position - transform.position;
            direction.y = 0.0f;
            joueur.Repousser(direction.normalized * gestionnaire.Difficulte.ForceRepousse + Vector3.up * forceVerticale);
        }
    }
}
