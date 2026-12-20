public class EtatChoixDifficulte : EtatCourse
{
    public override void OnEntrer(GestionnaireCourse course)
    {
        course.ActiverJoueur(false);
    }

    public override EtatCourse OnExecuter(GestionnaireCourse course)
    {
        if (course.ChoixEffectue)
        {
            return new EtatEnCourse();
        }
        return this;
    }
}
