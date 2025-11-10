using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praqtikuli
{
    internal class School
    {
        public string Courses { get; set; }
        public int StudentId { get; set; }


        public School( int studentId, string courses)
        {
             Courses = courses;
            StudentId = studentId;
        }


    }
}
