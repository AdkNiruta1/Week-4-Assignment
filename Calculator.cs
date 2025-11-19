// Task2

public class Calculator
{
    public void PrintWelcome()
    {
        Console.WriteLine("Welcome to the Calculator");

    }

    // Adding method with return type
    public int Add(int num1, int num2)
    {
        return num1 + num2;
    }

    //Multiplying method with optional parameter
    public int Multiply(int num1, int num2 = 1)
    {
        return num1 * num2;
    }
}