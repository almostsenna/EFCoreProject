//using ConsoleApp1.Data;
//using ConsoleApp1.Models;
//using System;
//using System.Collections.Generic;
//using System.Text;

//internal class Program
//{
//    private static void Main(string[] args)
//    {
//        Console.OutputEncoding = Encoding.UTF8;
//        Console.InputEncoding = Encoding.UTF8;

//        using var context = new HogwartsContext();


//        var newWizards = new List<Wizard>
//{
//    new Wizard
//    {
//        Name = "Гаррі Поттер",
//        House = "Грифіндор",
//        EnrollmentYear = 1991
//    },

//    new Wizard
//    {
//        Name = "Герміона Грейнджер",
//        House = "Грифіндор",
//        EnrollmentYear = 1991
//    },

//    new Wizard
//    {
//        Name = "Рон Візлі",
//        House = "Грифіндор",
//        EnrollmentYear = 1991
//    },

//    new Wizard
//    {
//        Name = "Драко Мелфой",
//        House = "Слизерин",
//        EnrollmentYear = 1991
//    },

//    new Wizard
//    {
//        Name = "Луна Лавґуд",
//        House = "Рейвенклов",
//        EnrollmentYear = 1992
//    }
//};

//        context.Wizards.AddRange(newWizards);
//        context.SaveChanges();

//        Console.WriteLine("=== Усі додані чарівники ===");

//        var allWizards = context.Wizards.ToList();

//        foreach (var wizard in allWizards)
//        {
//            Console.WriteLine($"Ім'я: {wizard.Name}, Факультет: {wizard.House}, Рік вступу: {wizard.EnrollmentYear}");
//        }


//        Console.WriteLine();
//        Console.WriteLine("=== Чарівники факультету Грифіндор ===");

//        var gryffindorWizards = context.Wizards
//            .Where(w => w.House == "Грифіндор")
//            .ToList();

//        foreach (var wizard in gryffindorWizards)
//        {
//            Console.WriteLine($"Ім'я: {wizard.Name}, Рік вступу: {wizard.EnrollmentYear}");
//        }



//        var ron = context.Wizards
//            .FirstOrDefault(w => w.Name == "Рон Візлі");

//        if (ron != null)
//        {
//            ron.EnrollmentYear = 1992;
//            context.SaveChanges();

//            Console.WriteLine();
//            Console.WriteLine("Рік вступу Рона Візлі оновлено на 1992.");
//        }
//        else
//        {
//            Console.WriteLine();
//            Console.WriteLine("Рона Візлі не знайдено в базі даних.");
//        }
//    }
//}