using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqWithAggregateOpertors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> marks= new List<int>() { 90, 80, 70, 60, 50 ,32,43,67};

            // sql query : select sum(marks) from marks
            var sum = marks.Sum();
            Console.WriteLine(sum);

            var totalElements = marks.Count();//to get the total count use Count() method

            Console.WriteLine("Total Elements: {0}", totalElements);

            var evennumberQuery = from i in marks
                                  where i % 2 == 0
                                  select i;//this is normal linq query syntax to display the even numbers
            var evennumberQuery1 = marks.Where(i => i % 2 == 0);//this is the method syntax for the above query syntax
            foreach (var item in evennumberQuery)
            {
                Console.WriteLine("Even Number: {0}", item);
            }
            Console.WriteLine("display odd numbers");
            //tO SEE THE ODD NUMBERS DATA
            var oddnumberQuery = from i in marks
                                 where i % 2 != 0
                                 select i;//this is normal linq query syntax to display the odd numbers
            var oddnumberQuery1 = marks.Where(i => i % 2 != 0);//this is the method syntax for the above query syntax
            foreach (var item in oddnumberQuery1)
            {
                Console.WriteLine("Odd Number:" + item);
            }

            Console.ReadLine();
        }
    }
}
