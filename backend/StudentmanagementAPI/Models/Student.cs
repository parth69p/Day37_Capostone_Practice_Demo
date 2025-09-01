// here is the model class we use to represent a student
namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string email { get; set; }

        // public ICollection<Enrollment>? Enrollments { get; set; }


        //json sample data  for that model 
        
    }
}