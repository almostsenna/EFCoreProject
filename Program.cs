using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Text;
namespace ConsoleApp1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            using var context = new HogwartsContext();

            var houseParameter = new SqlParameter(
                "@House",
                "Грифіндор");

            var wizards = context.Wizards
                .FromSqlRaw(
                    "EXEC dbo.sp_GetWizardsByHouse @House",
                    houseParameter)
                .ToList();

            foreach (var wizard in wizards)
            {
                Console.WriteLine(
                    $"Wizard: {wizard.Name}, " +
                    $"House: {wizard.House}, " +
                    $"Year: {wizard.EnrollmentYear}");
            }
        }
    }
}
