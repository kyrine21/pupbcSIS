namespace pupbcSIS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string studentUser = "KyrineGanda";
            string studentPass = "kyrineganda123";

            Console.Write("Enter User: ");
            string studentUserInput = Console.ReadLine();

            Console.Write("Enter Password: ");
            string studentPassInput = Console.ReadLine();


            if (studentUserInput == studentUser && studentPassInput == studentPass)
            {
                Console.WriteLine("Welcome " + studentUser + "!");
            }

            else
            {
                Console.WriteLine("Invalid Input!");
            }

        }
    }
}