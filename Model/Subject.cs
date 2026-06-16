using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelCollegeSchool.Model
{
    public class Subject
    {
        public int SubjectId { get; set; }// primary key = id
        public string Title { get; set; }
        public string Description { get; set; }

        public List<StudentSubject> StudentSubjects { get; set; } = new List<StudentSubject>();
    }
}
