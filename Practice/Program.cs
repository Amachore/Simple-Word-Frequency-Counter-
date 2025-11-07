using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
//Vaughn Uriel Balane
namespace Pre_activity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] accessLogIDs = { 11, 22, 33, 444, 5, 61, 76, 89, 90, 1990, 1990 };
            int mid = accessLogIDs[accessLogIDs.Length / 2];
            int DisplayAll = accessLogIDs.Length;
            typeof(int).GetMethods()



            Console.WriteLine($"Displaying all indexes of the array ");
            Console.WriteLine(DisplayAll);
            Console.WriteLine("Access Log IDs:");
            Console.WriteLine("----------------");
            Console.WriteLine("The IDs are: ");
            Console.WriteLine("----------------");
            Console.WriteLine("The duplicate IDs are: 1990");
            Console.WriteLine("----------------");
            Console.WriteLine("The middle ID is: ");
           
            for (int i = 0; i < accessLogIDs.Length; i++)
            {
                Console.WriteLine(accessLogIDs[i]);
            }
            Console.WriteLine($"The middle ID is {mid}");
            Console.ReadKey();
        }

    }
}

/*function to get the middle 
 * have a function to detect the duplicate IDs. All duplicates must be stored in an array. There must be a new collection 
 * have a function to announce all IDs
 * have a function to =store duplicate sa array. when duplicate it, array ng duplicate ang tatawagin

/*
    Constant Time (hanapin agad)
    Logarithmic (binary search)
    Linear (has single loops, insertion and deletion, non nested ),
    Quadratic (nested)
    Exponential (more nested and more loops)

Lesser yung mataas na complexity 
*/