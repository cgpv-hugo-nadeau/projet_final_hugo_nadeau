using UnityEngine;

public class EtatEnCourse : EtatCourse
{
    public override void OnEntrer(GestionnaireCourse course)
    {
        course.ActiverJoueur(true);
    }

    public override EtatCourse OnExecuter(GestionnaireCourse course)
    {
        course.AvancerChrono(Time.deltaTime);

        if (course.ArriveeAtteinte)
        {
            return new EtatTerminee();
        }
        if (course.PauseDemandee)
        {
            return new EtatPause(this);
        }
        return this;
    }
}
