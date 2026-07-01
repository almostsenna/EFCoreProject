//using ConsoleApp1.Data;
//using Microsoft.EntityFrameworkCore;
//using System.Text;
//namespace ConsoleApp1
//{
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var context = new HogwartsContext();

//            var wizards = context.Wizards
//            .Include(w => w.Wand)
//            .ToList();

//            foreach (var wizard in wizards)
//            {
//                Console.OutputEncoding = Encoding.UTF8;
//                Console.InputEncoding = Encoding.UTF8;
//                Console.WriteLine($"Wizard: {wizard.Name}, House: {wizard.House}, " +
//        $"Wand: {wizard.Wand?.CoreMaterial}");

//            }
//        }
//}}