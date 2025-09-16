namespace Week_2_C__Exercises_1_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-Exercise 1");
            string name = "Grace";
            int age = 25;
            Console.WriteLine($"Hello, my name is {name} and I am {age} years old.");

            Console.WriteLine("-Exercise 2");
            int length = 5;
            int width = 3;
            int area = length * width;
            Console.WriteLine($"The length of the rectangle is {length}.");
            Console.WriteLine($"The width of the rectangle is {width}.");
            Console.WriteLine($"The area of the rectangle is { area }.");

            Console.WriteLine("-Exercise 3");
            Console.WriteLine($"What is your favorite color?");
            string? color = Console.ReadLine();
            Console.WriteLine($"What is your favorite number?");
            string? number = Console.ReadLine();
            Console.WriteLine($"Your favorite color is {color} and your favorite number is {number}.");

            Console.WriteLine("-Exercise 4");
            Console.WriteLine($"What is the temperature in Farenheit?");
            string? tempInput = Console.ReadLine();
            Console.WriteLine($"The temperature in Celcius is {(Convert.ToDouble(tempInput) - 32) * 5 / 9}°C");

            Console.WriteLine("-Exercise 5");
            Console.WriteLine($"Guess a number!");
            string? number1 = Console.ReadLine();
            Console.WriteLine($"Guess a second number! :)");
            string? number2 = Console.ReadLine();
            Console.WriteLine($"The sum of your numbers is {Convert.ToInt32(number1) + Convert.ToInt32(number2)}.");
            Console.WriteLine($"The difference of your numbers is {Convert.ToInt32(number1) - Convert.ToInt32(number2)}.");
            Console.WriteLine($"The product of your numbers is {Convert.ToInt32(number1) * Convert.ToInt32(number2)}.");



        }
    }
}
