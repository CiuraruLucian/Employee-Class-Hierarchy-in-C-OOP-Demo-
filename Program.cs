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
            SalesPerson lucian = new SalesPerson();
            lucian.Age = 22;
            lucian.Name = "Lucian";
            lucian.SalesNumber = 50;
            lucian.DisplayStats();
            Console.ReadLine();
        }
    }
}
