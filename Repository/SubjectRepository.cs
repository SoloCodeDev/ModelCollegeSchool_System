using ModelCollegeSchool.Data;
using ModelCollegeSchool.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelCollegeSchool.Repository
{
    public class SubjectRepository
    {
        private readonly CollegeContext _context;

        public SubjectRepository(CollegeContext context)
        {
            _context = context;
        }

        public void Add(Subject subject )
        {
            _context.Subjects.Add( subject );
            _context.SaveChanges();
        }

        public Subject GetById(int id)
        {
            return _context.Subjects.Find(id);
        }

        public IQueryable<Subject> GetAll()
        {
            return _context.Subjects;
        }

        public void Update(Subject subject)
        {
            _context.Subjects.Update( subject );
            _context.SaveChanges();
        }

        public void Delete(Subject subject)
        {
            _context.Subjects.Remove( subject );
            _context.SaveChanges();
        }
    }
}
