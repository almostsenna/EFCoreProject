using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConsoleApp1.Models
{
    public partial class Wizard
    {
        public int WizardId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        [MaxLength(20)]
        public string House { get; set; } = null!;

        public string? BloodStatus { get; set; }

        [Column("YearEnrolled")]
        public int EnrollmentYear { get; set; }

        public virtual ICollection<HousePoint> HousePoints { get; set; } = new List<HousePoint>();

        public virtual Wand? Wand { get; set; }

        public virtual ICollection<Spell> Spells { get; set; } = new List<Spell>();
    }
}


