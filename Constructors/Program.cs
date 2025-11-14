using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructors
{
    class Employee
    {
        public int Id, Age;
        public string Address, Name;
        public bool IsPermanent;

        //default constructor /parameterless constructor
     /*  public Employee() {
            Id = 0;
            Age = 0;
            Address = null;
            Name = null;
            IsPermanent = false;
        } */
          //default constructor with values initialization
         public Employee()
        {
            Id = 1;
            Age = 20;
            Address = "kalaignar nagar";
            Name = "vishali";
            IsPermanent = true;
        }

        public void Display()
        {
            Console.WriteLine("Employee Id is:  " + Id);
            Console.WriteLine("Employee Name is:  " + Name);
            Console.WriteLine("Employee Age is:  " + Age);
            Console.WriteLine("Employee Address is:  " + Address);
            Console.WriteLine("Is Employee Permanent:  " + IsPermanent);
        }
    }

    //Passing arguments in the constructor.. to initialize different values at each instance of the class
    public class ParameterizedConstructor
    {
        int x;
        public ParameterizedConstructor(int i)
        {
            x = i; // assigning the value of x = i
            Console.WriteLine("Parameterized Construtor is called : " + i);
        }
        public void Display()
        {
            Console.WriteLine("value of x in parameteried constructor: " + x); // default value of x will be 0
        }
    }

    public class CopyConstructor
    {
        public int x;
        //Parametrized constructor
        public CopyConstructor(int i)
        {
            x = i;
        }
        //Copy Constructor
        public CopyConstructor(CopyConstructor obj)
        {
            x = obj.x;
        }

        public void Display()
        {
            Console.WriteLine("Value of x in copy constructor: " + x);
        }
    }

    /*public class StaticConstructors
    {
        static StaticConstructors()
        {
            Console.WriteLine("static constructor is called");
        }
    }*/
    internal class Program
    {
        int i;
        static int x;

        private Program()
        {
            Console.WriteLine("private constructor is called");
        }
        static Program()
        {
            x = 10;
            // i= 0; compile time error occurs as it is not static variable
            Console.WriteLine("static constructor is called");
        }
        static void Main(string[] args)
        {
            Employee e1 = new Employee(); // default constructor is called.. when we didn't declare the variable it will allocate default values
            e1.Display();
            Employee e2 = new Employee(); // by using this kind of initialization we cannot initialize variables.. both object will allocate same variables
            e2.Display();

            ParameterizedConstructor parameterizedConstructor = new ParameterizedConstructor(10);
            parameterizedConstructor.Display();

            CopyConstructor obj1 = new CopyConstructor(10);
            obj1.Display();
            CopyConstructor obj2 = new CopyConstructor(obj1); // passing the object as a parameter
            obj2.Display();

            Program p = new Program();
            Console.ReadKey();
        }
    }
}
