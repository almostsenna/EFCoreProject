using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;
namespace ConsoleApp1.Tests
{
    public class UnitTest1
    {
        [Fact]

        public void GetRavenclawWizards_ShouldReturnOnlyRavenclawStudents()
        {
            var options = new DbContextOptionsBuilder<HogwartsContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new HogwartsContext(options);

            context.Wizards.AddRange(
                new Wizard
                {
                    Name = "Гаррі Поттер",
                    House = "Грифіндор",
                    EnrollmentYear = 1991
                },
                new Wizard
                {
                    Name = "Луна Лавґуд",
                    House = "Рейвенкло",
                    EnrollmentYear = 1992
                }
            );

            context.SaveChanges();

            var result = context.Wizards
                .Where(w => w.House == "Рейвенкло")
                .ToList();

            Assert.Single(result);
            Assert.Equal("Луна Лавґуд", result[0].Name);
            Assert.All(result, w => Assert.Equal("Рейвенкло", w.House));
        }
        }
    }

// нарешті в мене завівся тест, юхууу)
