using ModelCollegeSchool.Data;
using ModelCollegeSchool.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelCollegeSchool.Repository
{
    public class StudentRepository

    {
        private readonly CollegeContext _context;
        public StudentRepository(CollegeContext context)
        {
            _context = context;
        }
        public void AddStudent(Student student)
        {
            _context.Students.Add(student); 
            _context.SaveChanges();
            

        }

        public Student GetById(int studentid)
        {
            return _context.Students.Find(studentid);
        }

        public IQueryable<Student> GetAll()
        {
            return _context.Students;
        }

        public void Update(Student student)
        {
            _context.Students.Update(student);
            _context.SaveChanges();
        }

        public void Delete(Student student)
        {
            _context.Students.Remove(student);
            _context.SaveChanges();
        }

       

    }
}
