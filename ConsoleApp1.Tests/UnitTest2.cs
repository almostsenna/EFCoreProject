using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1.Tests
{
    public class WizardTests
    {
        [Fact]
        public void AddWizards_WithSameName_ShouldThrowDbUpdateException()
        {
            using var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<HogwartsContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new HogwartsContext(options);

            context.Database.EnsureCreated();

            var firstWizard = new Wizard
            {
                Name = "Гаррі Поттер",
                House = "Грифіндор",
                EnrollmentYear = 1991
            };

            context.Wizards.Add(firstWizard);
            context.SaveChanges();

            var secondWizard = new Wizard
            {
                Name = "Гаррі Поттер",
                House = "Грифіндор",
                EnrollmentYear = 1991
            };

            context.Wizards.Add(secondWizard);

            Assert.Throws<DbUpdateException>(() =>
            {
                context.SaveChanges();
            });
        }
    }
}