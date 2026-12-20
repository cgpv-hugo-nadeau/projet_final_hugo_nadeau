using UnityEngine;

[CreateAssetMenu(fileName = "Chemin", menuName = "Parcours/Données de chemin")]
public class DonneesChemin : ScriptableObject
{
    [SerializeField, Tooltip("Nom affiché dans l'interface")]
    private string nomAffiche = "Moyen";

    [SerializeField, Tooltip("Couleur du nom dans l'interface")]
    private Color couleur = Color.white;

    public string NomAffiche => nomAffiche;

    public Color Couleur => couleur;
}
