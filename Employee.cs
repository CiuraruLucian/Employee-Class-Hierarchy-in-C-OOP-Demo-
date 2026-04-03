using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    public partial class Employee
    {
        
   
        //Properties

        public int Age
        {
            get { return empAge; }
            set { empAge = value; }
        }
        public string Name
        {
            get { return empName; }
            set
            {
                if (value.Length > 15)
                    Console.WriteLine("Error! Name length exceeds 15 characters");
                else
                    empName = value;
            }
        }

        // The ’int’ represents the type of data this property
        // encapsulates.

        public int ID // Note lack of parentheses.

        {
            get { return empId; }
            set { empId = value; }
        }

        public float Pay
        {
            get { return currPay; }
            set { currPay = value; }
        }


        public string SocialSecurityNumber
        {
            get { return empSSN; }
        }


        // Methods

        public void GiveBonus (float amount)
        {
            currPay += amount;
        }

        public void DisplayStats()
        {
            Console.WriteLine("Name: {0}", empName);
            Console.WriteLine("ID: {0}", empId);
            Console.WriteLine("Pay: {0}", currPay);
            Console.WriteLine("Age: {0}", empAge);
        }
        
    }
}
