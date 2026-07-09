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

            var wizardWands = context.WizardWandsView.ToList();

            foreach (var item in wizardWands)
            {
                Console.WriteLine(
                    $"Wizard: {item.WizardName}, " +
                    $"House: {item.House}, " +
                    $"Wand: {item.CoreMaterial}");
            }
        }
    }
}
