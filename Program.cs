using System;
class program 
{
    //Entry point of the program
    static void Main(string[] args)
    {
        Console.WriteLine("== Simple Calculator ==");

        //ask user for the first number
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        //ask the user the second number
        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        //ask user to choose an operation
        Console.Write("choose operation (+,-,*,/): ");
        string operation = Console.ReadLine();

        //variable to store the result of the calculation
        double result = 0;

        //using if-else statements to perform the chosen operation
        if (operation == "+")
            result = num1 + num2;
        else if (operation == "-")
            result = num1 - num2;
        else if (operation == "*")
            result = num1 * num2;
        else if (operation == "/")
            result = num1 / num2;
        else
        {

            Console.WriteLine("invalid operation");
        }

        //display the result of the calculation
        Console.WriteLine("Result: " + result);

        //call the method that performs the calculation and displays the result
        double calculationResult = Calculate(num1, num2, operation);
    }


    /// <summary>
    /// performs the calculation based on the provided numbers and operation
    /// </summary>
    /// ,<!-- <param name="num1">the first number</param> -->
    /// <!--/ , <param name="num2">the second number</param>-->
    /// <!--/ , <param name="operation">the operation to perform</param>-->
    /// <!--/ , <returns>the result of the calculation</returns>-->-->
    /// 

    static double Calculate(double num1, double num2, string operation)
    {
        //using switch statement to perform the chosen operation
        double result = 0;
        switch (operation) 
        
        {
            case "+":
                result = num1 + num2;
                break;
            case "-":
                result = num1 - num2;
                break;

                case "*":
                result = num1 * num2;
                break;

            case "/":
                //prevent division by zero 
                if (num2 == 0)
                { 
                    Console.WriteLine("Error: Division by zero is not allowed.");
                    return 0; // Return a default value or handle as needed
                }
                result = num1 / num2;
                break;

        }
        return result;
    }

}