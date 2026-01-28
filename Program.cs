using System;

namespace MathOperationApp
{
    // This class is responsible for performing a math operation
    // and displaying values to the console
    class Calculator
    {
        // This method does not return a value (void)
        // It takes two integer parameters
        // The first integer is used for a math operation
        // The second integer is displayed to the screen
        public void PerformOperation(int firstNumber, int secondNumber)
        {
            // Perform a math operation on the first integer
            int result = firstNumber * 2;

            // Display the result of the math operation
            Console.WriteLine("Result of math operation on first number: " + result);

            // Display the second integer to the screen
            Console.WriteLine("Second number displayed: " + secondNumber);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Calculator class
            // This allows us to access the methods inside the class
            Calculator calculator = new Calculator();

            // Call the method using positional parameters
            // The first number will be used for math
            // The second number will be displayed
            calculator.PerformOperation(5, 10);

            // Call the same method using named parameters
            // Named parameters improve readability and clarity
            calculator.PerformOperation(firstNumber: 8, secondNumber: 20);

            // Pause the console window so the output can be viewed
            Console.ReadLine();
        }
    }
}
