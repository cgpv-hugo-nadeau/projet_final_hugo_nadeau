
public class EtatTerminee : EtatCourse
{
    public override void OnEntrer(GestionnaireCourse course)
    {
        course.ActiverJoueur(false);
    }

    public override EtatCourse OnExecuter(GestionnaireCourse course)
    {
        return this;
    }
}
