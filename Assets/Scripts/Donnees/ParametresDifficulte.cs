using UnityEngine;

[CreateAssetMenu(fileName = "Difficulte", menuName = "Parcours/Paramètres de difficulté")]
public class ParametresDifficulte : ScriptableObject
{
    [SerializeField, Tooltip("Multiplicateur de la vitesse des obstacles animés (plateformes mobiles, balayeurs)")]
    private float vitesseObstacles = 1.0f;

    [SerializeField, Tooltip("Délai en s entre le moment où on touche une plateforme fragile et sa chute")]
    private float delaiAvantChute = 0.5f;

    [SerializeField, Tooltip("Délai en s avant qu'une plateforme fragile tombée réapparaisse")]
    private float delaiReapparition = 3.0f;

    [SerializeField, Tooltip("Force avec laquelle les balayeurs éjectent le joueur en m/s")]
    private float forceRepousse = 14.0f;

    public float VitesseObstacles => vitesseObstacles;
    public float DelaiAvantChute => delaiAvantChute;
    public float DelaiReapparition => delaiReapparition;
    public float ForceRepousse => forceRepousse;
}
