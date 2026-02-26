using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalAssingmentTest
{
    public class Employee
    {
        public string FullName { get; set; }
        public Department Department { get; set; }

        public Employee(string fullName, Department department)
        {
            FullName = fullName;
            Department = department;
        }

        //Deseralization 
        //public Employee() { }


    }
}

