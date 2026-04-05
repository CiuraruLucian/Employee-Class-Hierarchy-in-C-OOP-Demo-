using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    public class Manager : Employee
    {
        public int StockOptions { get; set; }

        public Manager()
        {

        }
        // As a general rule, all subclasses should explicitly call an
        //appropriate
        // base class constructor.
        public Manager(string fullName, int age, int empID,
        float currPay, string ssn, int numbOfStocks)
        : base(fullName, age, empID, currPay, ssn)
        {
            // This belongs with us!
            StockOptions = numbOfStocks;
        }

        public override void GiveBonus(float amount)
        {
            base.GiveBonus(amount);
            Random r = new Random();
            StockOptions += r.Next(500);
        }

        public override void DisplayStats()
        {
            base.DisplayStats();
            Console.WriteLine("Number of Stock Options: {0}", StockOptions);
        }
    }
}
