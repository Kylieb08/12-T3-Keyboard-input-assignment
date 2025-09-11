namespace _12_T3_Keyboard_input_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variables
            string name;
            int age, currentYear = DateTime.Now.Year, birthYear, num1, num2, num3;

            //Greetings
            Console.WriteLine("Hello! What's your name?");
            name = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine($"Nice to meet you, {name}! How old are you?");
            age = int.Parse(Console.ReadLine());
            Console.WriteLine();

            birthYear = currentYear - age;
            Console.WriteLine($"It is currently {currentYear}");
            Console.WriteLine($"You were born in {birthYear}.");

            //Adder
            Console.WriteLine();
            Console.WriteLine($"Well, {name}. Give me three integers and I, the all-powerfull computer, shall add them");
            Console.WriteLine("SO. What shall your first number be?");
            while (!int.TryParse(Console.ReadLine(), out num1))
            {
                Console.WriteLine("YOU INSOLENT CHILD! THAT IS NOT AN INTEGER! I DEMAND YOU OBEY ME!!!");
            }

            Console.WriteLine();
            Console.WriteLine("And your second?");
            while (!int.TryParse(Console.ReadLine(), out num2))
            {
                Console.WriteLine("YOU INSOLENT CHILD! THAT IS NOT AN INTEGER! I DEMAND YOU OBEY ME!!!");
            }

            Console.WriteLine();
            Console.WriteLine("And, at last. Your third number (do you know that many numbers?)");
            if (!int.TryParse(Console.ReadLine(), out num3))
            {
                Console.WriteLine("I knew it. Since you cannot even name three numbers, I shall choose one for you");
                Console.WriteLine("It will be in the range of 1 through 467");
            }
        }
    }
}
