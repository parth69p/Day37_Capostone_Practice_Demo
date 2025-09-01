// Enrollment model class

namespace StudentManagementAPI.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // we have defined the relation ship between enreollment student and cources
        public Student? Student { get; set; }
        public Course? Course { get; set; }
    }

    // sample data for postman : 
    // {
    //     "studentId": 1,
    //     "courseId": 1,
    //     "enrollmentDate": "2023-09-01"
    // }
}