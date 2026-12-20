using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ZoneChute : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out DeplacementJoueur joueur))
        {
            joueur.Reapparaitre();
        }
    }
}
