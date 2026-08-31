using UserValidationLibrary;

namespace ValidationTest
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.Write("Введіть ПІБ: ");
            string fullName = Console.ReadLine() ?? "";

            Console.Write("Введіть вік: ");
            string age = Console.ReadLine() ?? "";

            Console.Write("Введіть телефон (+380XXXXXXXXX): ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Введіть Email: ");
            string email = Console.ReadLine() ?? "";

            Console.WriteLine("\n--- Результати перевірки ---");

            Console.WriteLine(
                $"ПІБ: {(UserValidator.ValidateFullName(fullName) ? "коректне" : "некоректне")}"
            );

            Console.WriteLine(
                $"Вік: {(UserValidator.ValidateAge(age) ? "коректний" : "некоректний")}"
            );

            Console.WriteLine(
                $"Телефон: {(UserValidator.ValidatePhone(phone) ? "коректний" : "некоректний")}"
            );

            Console.WriteLine(
                $"Email: {(UserValidator.ValidateEmail(email) ? "коректний" : "некоректний")}"
            );
        }
    }
}