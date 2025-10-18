namespace Education.Domain;


public class Administrator : EducationLeader
{
    public override string ToString()
    {
        return $"{FirstName} {LastName}  (Managing: {ResponsibleCourses})";
    }
}