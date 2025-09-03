using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo02.Entities
{
    internal class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }
        public int Age { get; set; }
        public string Address { get; set; }


        public Department department { get; set; } 
        //public Department? Department { get; set; }

        public int WorkForId { get; set; } //fk
        public Department? Work_For { get; set; }


    }
}
