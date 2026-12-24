using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _01MyFirstProject
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // **************** Numbers *******************
             

            //int age;
            //age = 26;
            //Console.WriteLine("Age : " + age);



            //int age = 26;
            //Console.WriteLine("My age is {0}", age);


            string name = "Moaz";
            int age = 27;
            //Console.WriteLine("My Name is {0} , My age is {1}", name, age);
            Console.WriteLine($"My Name is {name} , My age is {age}");


            long bigNumber = 90000000L;
            Console.WriteLine(bigNumber);


            Console.WriteLine(int.MaxValue);
            Console.WriteLine(int.MinValue);

            Console.WriteLine(long.MaxValue);
            Console.WriteLine(long.MinValue);



            Console.ReadLine();
        }
    }
}
