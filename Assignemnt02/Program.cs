
using Assignment01.Contexts;
using Assignment01.Entities;

namespace Assignemnt02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using ITIDbContext context = new ITIDbContext();


            #region CRUD Create
            //Student student = new Student() { FName = "Hussein", LName = "Mahmoud", Age = 22 };
            //context.Students.Add(student);

            //Instructor instructor = new Instructor() { Name = "Hatem" };
            //context.Instructors.Add(instructor);


            //Department department = new Department() { Name = "HR" };
            //context.Departments.Add(department);

            //context.SaveChanges(); 
            #endregion

            #region CRUD Read
            //var result = context.Instructors.Where(i => i.Id == 3).FirstOrDefault();

            //Console.WriteLine(result.Name); 
            #endregion

            #region CRUD Update
            //var result = context.Instructors.Where(i => i.Id == 3).FirstOrDefault();
            //result.Name = "Hussein";
            //context.SaveChanges(); 
            #endregion

            #region Delete
            //var result = context.Instructors.Where(i => i.Id == 3).FirstOrDefault();

            //context.Remove(result);


            //context.SaveChanges();
            #endregion




        }
    }
}
