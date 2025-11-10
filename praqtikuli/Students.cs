using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace praqtikuli
{
    internal class Students
    {

        public string Name { get; set; }

        public long Id { get; set; }

        public int Age { get; set; }


        public Students(string name , long id , int age)
        {
            if (id.ToString().Length < 10)
            {
                Console.WriteLine("your id is wrong ");
            }
            else
            {

                Name = name;
                Id = id;
                Age = age;
            }
            
        }


        public Students(string name, int id)
        {
            Name = name;
            Id = id ;
        }




    }
}
