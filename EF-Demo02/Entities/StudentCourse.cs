using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo02.Entities
{
    internal class StudentCourse
    {
        public int StudentId { get; set; }
        public int CourseId { get; set; }

        //public List<Student> Students { get; set; }
        //public List<Course> Courses { get; set; }

        double Grade { get; set; } 
    }
}
