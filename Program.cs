using ModelCollegeSchool.Data;
using ModelCollegeSchool.Model;
using ModelCollegeSchool.Repository;

namespace ModelCollegeSchool
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (var context = new CollegeContext())
            {
                var studentRepo = new StudentRepository(context);
                var subjectRepo = new SubjectRepository(context);




                // Add new Subject 

                var math = new Subject { Title = "Math", Description = "Mathematics" };
                subjectRepo.Add(math);

                var student = new Student
                {
                    FirstName = "Smith",
                    LastName = "Emeka",
                    DateOfBirth = new DateTime(2000, 2, 2),
                    PhoneNumber = "09085678562",
                    Email = "@gmail.com",
                    grade = "10"
                };
                studentRepo.AddStudent(student);


                // Link student to Subject
                var studentSubject = new StudentSubject
                {
                    StudentId = student.StudentId,
                    subjectId = math.SubjectId,
                };

                
                context.SaveChanges();
                
                // Read
                var studentsWithSubjects = context.Students
                    .Select(s => new
                    {
                        s.StudentId,
                        s.FirstName,
                        s.LastName,

                        Subjects = s.StudentSubjects.Select(ss => ss.Subject.Title).ToList()



                    }).ToList();


                foreach(var s in studentsWithSubjects)
                {
                    Console.WriteLine($"{s.FirstName} {s.LastName} is enrolled in: {string.Join(", ", s.Subjects)}");
                }

                // update 
                var toUpdate = studentRepo.GetById(student.StudentId);
                if (toUpdate != null )
                {
                    toUpdate.LastName = "Smith";
                    studentRepo.Update(toUpdate);


                }
             



                var studentToRemove = studentRepo.GetById(student.StudentId);
                if (studentToRemove != null )
                {
                    studentRepo.Delete(studentToRemove);
                    
                }
                Console.WriteLine($"{student.FirstName} {student.LastName} is Removed from the List: "); 
                context.Students.Remove(student);
                context.SaveChanges();


                subjectRepo.GetAll();
                context.Subjects.ToList();

                Console.WriteLine($"The list of all subject is: {math} ");
                context.SaveChanges();

                    
                    

            }


           
        }
    }
}
