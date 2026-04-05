using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("***** The Employee Class Hierarchy *****\n");
            SalesPerson lucian = new SalesPerson("Lucian", 22, 13, 3500, "111-22-4444", 31);
            lucian.GiveBonus(200);
            lucian.DisplayStats();
            Manager ciuraru = new Manager("Ciuraru", 50, 92, 100000, "333-23-2322",9000);
            ciuraru.GiveBonus(300);
            ciuraru.DisplayStats(); 
            Console.ReadLine();
        }
    }
}
