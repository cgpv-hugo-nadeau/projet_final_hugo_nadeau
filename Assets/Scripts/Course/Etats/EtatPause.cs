using UnityEngine;

public class EtatPause : EtatCourse
{
    private EtatCourse etatPrecedent;

    public EtatPause(EtatCourse etatPrecedent)
    {
        this.etatPrecedent = etatPrecedent;
    }

    public override void OnEntrer(GestionnaireCourse course)
    {
        Time.timeScale = 0.0f;
    }

    public override EtatCourse OnExecuter(GestionnaireCourse course)
    {
        if (course.PauseDemandee)
        {
            return etatPrecedent;
        }
        return this;
    }

    public override void OnSortir(GestionnaireCourse course)
    {
        Time.timeScale = 1.0f;
    }
}
