using ConsoleApp1.Data;

namespace ConsoleApp1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var context = new HogwartsContext();

            var wizards = context.Wizards.ToList();

            foreach (var wizard in wizards)
            {
                Console.WriteLine($Wizards)
            }
    }
}}