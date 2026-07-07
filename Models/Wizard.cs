using System;
using System.Collections.Generic;

namespace ConsoleApp1.Models
{
    public partial class Wizard
    {
        public int WizardId { get; set; }

        public string Name { get; set; } = null!;

        public string House { get; set; } = null!;

        public string? BloodStatus { get; set; }

        public virtual ICollection<HousePoint> HousePoints { get; set; } = new List<HousePoint>();

        public virtual Wand? Wand { get; set; }
     
        public string? Patronus { get; set; }  // Task 2
        public int EnrollmentYear { get; internal set; }
    }
}


