using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praqtikuli
{
    internal class Employees
    {
        public string Name { get; set; }
        public double Salary { get; set; }
        public string Department { get; set; }


        public Employees(string name, string department , int salary) 
        {
            Name = name;
            Salary = salary;
            Department = department;
        }



        public Employees(string name, double salary)
        {
            Name = name;
            Salary = salary;
        }



    }
}
