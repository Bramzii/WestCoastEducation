namespace Education.Domain
{
    public class Course
    {
        public string CourseId { get; set; } = "";
        public string Title { get; set; } = "";
        public string CourseLength { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public CourseType Type { get; set; }
        public List<Student> Student { get; set; } = new();
        public List<Teacher> Teacher { get; set; } = new();
        public List<Administrator> Administrator { get; set; } = new();
        public List<EducationLeader> EducationLeader { get; set; } = new();

        public bool AddStudent(Student s)
        {
            foreach (var st in Student)
            {
                if (st.PersonalIdentityNumber == s.PersonalIdentityNumber)
                {
                    return false;
                }
            }
            Student.Add(s);
            return true;
        }

        public bool AddTeacher(Teacher t)
        {
            foreach (var te in Teacher)
            {
                if (te.PersonalIdentityNumber == t.PersonalIdentityNumber)
                {
                    return false;
                }
            }
            Teacher.Add(t);
            return true;
        }
        public bool AddAministrator(Administrator a)
        {
            foreach (var ad in Administrator)
            {
                if (ad.PersonalIdentityNumber == a.PersonalIdentityNumber)
                {
                    return false;
                }
            }
            Administrator.Add(a);
            return true;
        }



    }
}





