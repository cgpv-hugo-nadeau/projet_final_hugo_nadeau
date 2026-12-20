public abstract class EtatCourse
{
    public virtual void OnEntrer(GestionnaireCourse course) { }
    public abstract EtatCourse OnExecuter(GestionnaireCourse course);
    public virtual void OnSortir(GestionnaireCourse course) { }
}
