using praqtikuli;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

internal class Program
{


    private static void Main(string[] args)
    {


        // Where მეთოდის დავალება:** გქონდეს რიცხვების სია(1 - 100) და გამოიყენე `Where` მეთოდი, რომ მოძებნო ყველა ისეთი რიცხვი, რომელიც 5 - ზე იყოფა.


        List<int> numbers = new List<int>();

       for (int i = 1; i <=100; i++)
        {
            numbers.Add(i);
        }

        var devidedByFive = numbers.Where(X => X % 5 == 0);

        foreach ( var num in devidedByFive )
        {
            Console.WriteLine(num);
        }


        //Select მეთოდის დავალება:**
        //შექმენი სტუდენტების სია, სადაც თითოეულ სტუდენტს აქვს `Id`, `Name`, და `Age`. გამოიყენე `Select` მეთოდი, რათა აიღო სტუდენტების მხოლოდ სახელები და მათი ასაკები.


        List<Students> students = new List<Students>()
        {
            new Students("jeko", 101010011001, 26),
            new Students("zvio",101110100100,25),
            new Students("davita", 101101100101,18),
            new Students("besika", 100010110011,22),
        };

       var thisStudentName = students.Select(x => x.Name).ToList();
        var thisStudentId = students.Select(x => x.Id).ToList();

        for ( int i = 0;  i < students.Count; i++ )
        {
            Console.WriteLine($"{thisStudentName[i]} - {thisStudentId[i]}");
        }



        //OrderBy მეთოდის დავალება:**
        //შექმენი პროდუქტების სია, სადაც თითოეულ პროდუქტს აქვს `Name` და `Price`. გამოიყენე `OrderBy`, რომ დაალაგო პროდუქტები ფასის მიხედვით ზრდადობით.

        Dictionary<string, int> product = new Dictionary<string, int>()
        {
            {"banani",2 },
            {"shaqari", 3 },
            {"wyali",1 },
            {"xorci",4 }
        };


        var sorted = product.OrderBy(x => x.Value).ToList();

        for (int i = 0;i < sorted.Count;i++)
        {
            Console.WriteLine($"{sorted[i].Key}-{sorted[i].Value}");
        }

        

        // OrderByDescending მეთოდის დავალება:**
        //გამოიყენე იგივე პროდუქტების სია და `OrderByDescending`, რომ დაალაგო პროდუქტები ფასის მიხედვით კლებადობით.

        var sortedDescending = product.OrderByDescending(x => x.Value).ToList();

        for(int i = 0; i < sortedDescending.Count; i++)
        {
            Console.WriteLine($"{sortedDescending[i].Key}-{sortedDescending[i].Value}");
        }




        //GroupBy მეთოდის დავალება:**
        //შექმენი თანამშრომლების სია, სადაც თითოეულ მათგანს აქვს `Department` და `Salary`. გამოიყენე `GroupBy`, რომ დაჯგუფო თანამშრომლები დეპარტამენტის მიხედვით.

        List<Employees> employee = new List<Employees>()
        {
            new Employees("jeko","programer", 10000),
            new Employees("giorgi", "Ceo", 10000),
            new Employees("Lana","cashier",3000),
            new Employees("lasha","programer",10000),
            new Employees("daviti","programer",10000)

        };

        var grouped = employee.GroupBy(x => x.Department);

      
        foreach (var group in grouped)
        {
            Console.WriteLine($"department: {group.Key}");

            foreach (var U in group)
            {
                Console.WriteLine($"{U.Name}-{U.Salary}");
            }
        }


        //Join მეთოდის დავალება:**
        //გქონდეს ორი სია: სტუდენტები და კურსები, სადაც თითოეულ სტუდენტს აქვს `Id`, ხოლო თითოეულ კურსს აქვს `StudentId` და `CourseName`. გამოიყენე `Join`, რომ შეაერთო სტუდენტების სახელები და კურსები.

        List<Students> students2 = new List<Students>()
        {
            new Students ("jeko", 100111 ),
            new Students("gia", 110011 ),
            new Students("lasha",101010 ),
            new Students("lana",111001 ),
            new Students("dato", 111101 )
        };


        List<School> schools = new List<School>()
        {
            new School(100111,"programireba"),
            new School( 101010,"programireba"),
            new School( 111001,"bugalteria"),
            new School(110011,"injineria"),
            new School(111101,"veterinaria")
        };



        // Count მეთოდის დავალება:**
        //გქონდეს სახელების სია, და გამოიყენე `Count` მეთოდი, რომ დათვალო რამდენი სახელი შეიცავს ასო "a" - ს.



        List<string> names = new List<string>() { "aleqsandre", "lasha", "jeko", "girogi", "nika" };


        var aNames = names.Count(x => x.Contains("a"));

        Console.WriteLine(aNames);


        // Sum მეთოდის დავალება:**
        //გქონდეს რიცხვების სია და გამოიყენე `Sum`, რომ გამოიანგარიშო ყველა რიცხვის ჯამი.


        List<int> numbers2 = new List<int>() { 1, 2, 3, 4, 5 };

        var total = numbers2.Sum(x => x);

        Console.WriteLine(total);


        //Average მეთოდის დავალება:**
        //გქონდეს თანამშრომლების სია, სადაც თითოეულ თანამშრომელს აქვს `Salary`. გამოიყენე `Average`, რომ გამოიანგარიშო თანამშრომლების საშუალო ხელფასი.


        List<Employees> employees2 = new List<Employees>()
        {
            new Employees("jeko",100),
            new Employees("lasha",100),
            new Employees("giorgi", 50),
            new Employees("lana",50)
        };


        var avrg = employees2.Average(x => x.Salary);

        Console.WriteLine(avrg);




        //Max მეთოდის დავალება:**
        //გქონდეს პროდუქტების სია, სადაც თითოეულ პროდუქტს აქვს `Price`. გამოიყენე `Max`, რომ იპოვო ყველაზე მაღალი ფასი.



        Dictionary<string, int> product2 = new Dictionary<string, int>()
        {
            {"banani",2 },
            {"shaqari", 3 },
            {"wyali",1 },
            {"xorci",4 }
        };

        var highest = product2.Max(x => x.Value);
        Console.WriteLine(highest);






        //Min მეთოდის დავალება:**
        //გამოიყენე იგივე პროდუქტების სია და `Min`, რომ იპოვო ყველაზე დაბალი ფასი.

        var lowest = product2.Min(x => x.Value);
        Console.WriteLine(lowest);



        //First მეთოდის დავალება:**
        //გქონდეს რიცხვების სია და გამოიყენე `First`, რომ იპოვო პირველი რიცხვი, რომელიც მეტია 10 - ზე.


        List<int> numbers3 = new List<int>() { 1, 12, 20, 15, 30, 14 };

        var findNumber = numbers3.First(x => x % 10 == 0);

        Console.WriteLine(findNumber);



        //FirstOrDefault მეთოდის დავალება:**
        //გამოიყენე იგივე რიცხვების სია და `FirstOrDefault`, რომ იპოვო პირველი რიცხვი, რომელიც მეტია 100 - ზე.თუ ასეთი არ არსებობს, დაბრუნდეს ნულოვანი მნიშვნელობა.


        var withoutError = numbers3.FirstOrDefault(x => x % 100 == 0);
        Console.WriteLine(withoutError);





        //Distinct მეთოდის დავალება:**
        //გქონდეს სტუდენტების სახელების სია, სადაც ზოგიერთ სახელზე განმეორება ხდება. გამოიყენე `Distinct`, რომ მიიღო მხოლოდ უნიკალური სახელები.


        List<string> studentNames = new List<string>() { "jeko", "lasha", "jeko", "giorgi", "giorgi", "nika" };

        var uniq = studentNames.Distinct();
        
        foreach( var i in uniq )
        {
            Console.WriteLine(i);
        }





        //Any მეთოდის დავალება:**
        //გქონდეს რიცხვების სია და გამოიყენე `Any`, რომ შეამოწმო, არსებობს თუ არა სია, რომელშიც რიცხვი 50 - ზე მეტია.


        var ifThereIs = numbers3.Any(x => x > 50);

        Console.WriteLine(ifThereIs);














    }
}