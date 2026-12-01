using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба6
{
    public class Course
    {
        private Student enrolledStudent;

        public void EnrollStudent(Student student)
        {
            enrolledStudent = student;
        }

        public Student GetStudent()
        {
            return enrolledStudent;
        }
    }
}
