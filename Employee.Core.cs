using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employees
{
    public partial class Employee
    {
        //Field Data or the state of the class
        private string empName;
        private int empId;
        private float currPay;
        private string empSSN;
        // New field and property : Properties (as opposed to accessor and mutator methods) also make your types easier to
        // manipulate, in that properties are able to respond to the intrinsic operators of C#.
        private int empAge;

        // Updated constructors

        public Employee() { }

        public Employee(string name, int id, float pay)
        : this(name, id, pay, 0) { } // Constructor chaining removes this duplication. Provides Default Values. The constructor that doesn't receive age automatically sets age to 0.

        public Employee(string name, int id, float pay, int age)
        {
            Name = name;
            ID = id;
            Pay = pay;
            Age = age;

        }
        public Employee(string name, int age, int id, float pay, string
        ssn) : this(name, id, pay, age)
        {
            empSSN = ssn;
        }

    }
}
