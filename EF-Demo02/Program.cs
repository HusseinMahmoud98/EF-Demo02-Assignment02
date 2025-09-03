using EF_Demo02.Contexts;
using EF_Demo02.Entities;
using Microsoft.EntityFrameworkCore;

namespace EF_Demo02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region CRUD Operations
            #region CRUD Operations Introduction
            //CRUD Operations [Create - Read- Update - Delete]

            //AppDbContext context = new AppDbContext();
            //try
            //{
            //    //Code

            //}
            //finally
            //{
            //    context.Dispose();
            //}


            //using (AppDbContext context = new AppDbContext())
            //{


            //}

            //using AppDbContext context = new AppDbContext(); 
            #endregion

            #region CRUD [Create]
            // Create - Insert
            //using AppDbContext context = new AppDbContext();

            //var employee = new Employee()
            //{
            //    Name = "Hussein",
            //    Salary = 10000,
            //    Address = "Cairo"
            //};

            //Console.WriteLine(context.Entry(employee).State); //Deattached

            ////context.Add(employee);
            //context.Employees.Add(employee);

            //Console.WriteLine(context.Entry(employee).State); //Added

            //var result  = context.SaveChanges();

            //Console.WriteLine(result); //1 

            //Console.WriteLine(context.Entry(employee).State); //Unchanged

            //employee.Name = "Mahmoud";

            //Console.WriteLine(context.Entry(employee).State); //Modified
            //result = context.SaveChanges();

            //Console.WriteLine(context.Entry(employee).State); //Unchanged
            //Console.WriteLine(result); //1

            //Console.WriteLine(context.Entry(employee).State);
            //context.Entry(employee).State = EntityState.Added;
            //Console.WriteLine(context.Entry(employee).State);

            //context.SaveChanges();
            //Console.WriteLine(context.Entry(employee).State); 
            #endregion

            #region CRUD [Read]
            //using AppDbContext context = new AppDbContext();

            //var Result = context.Employees.Where(e => e.Id == 20).FirstOrDefault();

            //Console.WriteLine(Result?.Name);

            //Console.WriteLine(context.Entry(Result).State); //Unchanged

            #endregion

            #region CRUD [Update]

            //using AppDbContext context = new AppDbContext();

            //var result = context.Employees.FirstOrDefault(e => e.Id == 20);

            //Console.WriteLine(context.Entry(result).State); //Unchanged

            //result.Name = "Esraa";
            //Console.WriteLine(context.Entry(result).State); //Modified

            //context.SaveChanges();
            //Console.WriteLine(context.Entry(result).State); //Unchanged

            //result.Name = "Magdi";
            //Console.WriteLine(context.Entry(result).State);//Modified

            //context.Update(result);
            //Console.WriteLine(context.Entry(result).State);//Modified

            //context.SaveChanges();
            //Console.WriteLine(context.Entry(result).State); //Unchanged
            #endregion

            #region CRUD [Delete]
            //using AppDbContext context = new AppDbContext();

            //var result = context.Employees.FirstOrDefault(e => e.Id == 20);
            //Console.WriteLine(context.Entry(result).State); //Unchanged

            //context.Remove(result);
            //Console.WriteLine(context.Entry(result).State); //Deleted


            //context.SaveChanges();
            //Console.WriteLine(context.Entry(result).State); //Detached

            #endregion 
            #endregion


        }
    }
}
