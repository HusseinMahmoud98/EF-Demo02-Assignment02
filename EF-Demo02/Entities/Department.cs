using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo02.Entities
{
    internal class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public int ManagerId {  get; set; }

        //[ForeignKey(nameof(Department.Manager))]
        public int EmpId { get; set; }
        public Employee? Manager { get; set; }  //Navigational Property

        public List<Employee>? employees { get; set; }


    }
       
}
