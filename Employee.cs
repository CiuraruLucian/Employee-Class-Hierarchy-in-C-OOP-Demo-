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

        // This method can be overridden by a derived class, because I used "virtual".
        public virtual void GiveBonus (float amount)
        {
            Pay += amount;
        }

        public virtual void DisplayStats()
        {
            Console.WriteLine("Name: {0}", empName);
            Console.WriteLine("ID: {0}", empId);
            Console.WriteLine("Pay: {0}", currPay);
            Console.WriteLine("Age: {0}", empAge);
            Console.WriteLine("SSN: {0}", SocialSecurityNumber);
        }
        
    }
}
