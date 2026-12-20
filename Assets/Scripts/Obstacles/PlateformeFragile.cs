using System.Collections;
using UnityEngine;


[RequireComponent(typeof(Animator))]
public class PlateformeFragile : MonoBehaviour
{
    [Header("Paramètres de la chute")]
    [SerializeField, Tooltip("Durée du clip de chute")]
    private float dureeChute = 1.2f;

    [SerializeField, Tooltip("Durée du clip de réapparition")]
    private float dureeReapparition = 0.4f;

    [Header("Références aux objets de jeu")]
    [SerializeField, Tooltip("Le gestionnaire de la course")]
    private GestionnaireCourse gestionnaire;

    [SerializeField, Tooltip("Le collider de la plateforme")]
    private Collider colliderPlateforme;

    private Animator animateur;
    private bool sequenceEnCours;

    private void Awake()
    {
        animateur = GetComponent<Animator>();
    }

    public void Toucher()
    {
        if (!sequenceEnCours)
        {
            StartCoroutine(SequenceChute());
        }
    }

    private IEnumerator SequenceChute()
    {
        sequenceEnCours = true;
        ParametresDifficulte difficulte = gestionnaire.Difficulte;

        animateur.SetTrigger("Trembler");
        yield return new WaitForSeconds(difficulte.DelaiAvantChute);

        animateur.SetTrigger("Tomber");
        colliderPlateforme.enabled = false;
        yield return new WaitForSeconds(dureeChute + difficulte.DelaiReapparition);

        animateur.SetTrigger("Reapparaitre");
        yield return new WaitForSeconds(dureeReapparition);
        colliderPlateforme.enabled = true;

        sequenceEnCours = false;
    }
}
