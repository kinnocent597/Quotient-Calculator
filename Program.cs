using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Methods
            //Predicate method is a bool
            double dNumerator = GetNumber("Enter the  numerator: ");
            double dDenominator = GetNumber("Enter the denominator: ");
            double dAnswer = Divide(dNumerator, dDenominator);

            Console.WriteLine();
            Console.WriteLine("The Quotient is " + dAnswer.ToString("F2"));

            Isanother();
            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();
        }

        private static void Isanother()
        {
            char cChoice = ' ';
            do
            {
                Console.WriteLine("Would you like to continue? (Y/N)");
                cChoice = char.Parse(Console.ReadLine().ToUpper());

                if (cChoice == 'y')
                {
                    double dNumerator = GetNumber("Enter the  numerator: ");
                    double dDenominator = GetNumber("Enter the denominator: ");
                    double dAnswer = Divide(dNumerator, dDenominator);

                    Console.WriteLine();
                    Console.WriteLine("The Quotient is " + dAnswer.ToString("F2"));
                }
                else if (cChoice == 'N')
                {
                    Console.WriteLine("End of program");
                }
            } while (cChoice == 'Y');

        }

        private static double Divide(double dNumerator, double dDenominator)
        {
            double dAnswer = dNumerator / dDenominator;
            if (dDenominator < 0)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            return dAnswer;
        }

        private static double GetNumber(string v)
        {
            double dNumerator;
 
            bool isValid = true;
            
            do
            {
                Console.Write(v);
                isValid = double.TryParse(Console.ReadLine(),out dNumerator);
                if (!isValid) 
                {
                    
                    Console.WriteLine("Invalid Input , Please enter a valid number (1- infinity) ");
                }
                
            } while (isValid == !true);
            return dNumerator;
        }
    }
}
