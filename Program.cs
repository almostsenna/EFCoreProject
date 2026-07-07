using ConsoleApp1.Data;
using ConsoleApp1.Models;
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

            var hermione = context.Wizards
                .FirstOrDefault(w => w.Name == "Герміона Грейнджер");

            if (hermione != null)
            {
                context.Wizards.Remove(hermione);
                context.SaveChanges();

                Console.WriteLine("Герміону видалено з бази даних.");
            }
            else
            {
                Console.WriteLine("Герміону в базі не знайдено.");
            }
        }
    }
    }
