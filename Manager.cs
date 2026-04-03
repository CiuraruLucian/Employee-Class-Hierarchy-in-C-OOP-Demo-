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
    }
}
