using System;
public class Program
{
    public static void Main()
    {


            //Task1
        // creating a first object
        Student s1 = new Student();
        s1.name = "Niruta";
        s1.age= 23;
        s1.course= "IT";

        // creating a second object
        Student s2 = new Student();
        s2.name = "Nabina";
        s2.age = 24;
        s2.course = "ITnformation Technology";

        //Displaying values of first student
        Console.WriteLine(" Student 1 ");
        Console.WriteLine("Name:" + s1.name);
        Console.WriteLine("Age:" + s1.age);
        Console.WriteLine("Course:" + s1.course);

        //Displaying the values of second student
        Console.WriteLine(" Student 2 ");
        Console.WriteLine("Name:" + s2.name);
        Console.WriteLine("Age:" + s2.age);
        Console.WriteLine("Course:" + s2.course);


        //Displaying static field
        Console.WriteLine("/nCollege Name (Static Field): " + Student.collegeName);

        //Task2

        // creating object of calculator

        Calculator calc = new Calculator();
        
        // calling the welcome method
        calc.PrintWelcome();

        //calling the add method
        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition:" + sum);

        // calling the Multiply method with both values
        int product1 = calc.Multiply(5,3);
        Console.WriteLine("Multiplication (5*3):" + product1);

        //calling the multiply method with only one value
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default):" + product2);


        // Task3

        // creating object

        ParameterDemo demo = new ParameterDemo();

        // calling increase(ref)
        int value = 5;
        demo.Increase(ref value);
        Console.WriteLine("Value after Increase:" + value);

        // calling getfullname
        String myName;
        demo.GetFullName(out myName);
        Console.WriteLine("Full Name:" + myName);

        // calling sumAll
        int total = demo.SumAll(10, 20, 30, 40);
        Console.WriteLine("Sum of all numbers:" + total);


        // Task4

        // object using default constructor
        Player p1 = new Player();
        Console.WriteLine("Player 1 Details:");
        Console.WriteLine("Name:" + p1.playerName);
        Console.WriteLine("Level:" + p1.level);
        Console.WriteLine("Health:" + p1.health);

        Console.WriteLine("-------------------");

        // object using parameterized constructor

        Player p2 = new Player("Niru", 5, 100);
        Console.WriteLine("Player 2 details:");
        Console.WriteLine("Name:" + p2.playerName);
        Console.WriteLine("Level:" + p2.level);
        Console.WriteLine("Health:" + p2.health);

        // Task5
        // Enum and Day checking
        Console.Write("Enter a day:");
        String inputDay = Console.ReadLine().Trim().ToLower();

        DayType dayType;

        if (inputDay == "friday" || inputDay == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }
        Console.WriteLine("It is:" + dayType);

        // Record and with expression

        // creating first object

        Book b1 = new Book("c# Basics", "Oskar Nepal", 450.50);

        // creating second object
        Book b2 = b1 with { title = "Advanced c#", price = 550.75};

        // printing first object
        Console.WriteLine("\n---- First Bokk ---");
        Console.WriteLine($"Title: {b1.title}");
        Console.WriteLine($"Author:{b1.author}");
        Console.WriteLine($"Price:{b1.price}");

        // Deconstruct second object
        var (title, author, price) = b2;

        Console.WriteLine("\n--- Second Book (Deconstructed) ---");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Author:{author}");
        Console.WriteLine($"Price:{price}");


        // Task6

        Console.Write("Enter masks:");
        int marksValue;
       if  (!int.TryParse(Console.ReadLine(), out   marksValue))
        {
            Console.WriteLine("Invalid input for marks.");
            return;
        }

        Console.Write("Enter total:");
        int totalValue;
        if (!int.TryParse(Console.ReadLine(), out  totalValue))
        {
            Console.WriteLine("Invalid input for toal.");
            return;
        }

        if (totalValue == 0)
        {
            Console.WriteLine("Total cannot be zero.");
            return;
        }

       // double percentage = marks / total * 100;
       //if here error occur because When two integers are divided result is also an integer and it removes decimal values
       //so  We must ensure that we perform double division not integer division.

       double percentage = (double)marksValue / totalValue * 100;


        Console.WriteLine("Percentage = " + percentage);

        
        



    }
}