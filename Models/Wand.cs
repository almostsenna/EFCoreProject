using System;
using System.Collections.Generic;

namespace ConsoleApp1.Models
{
    public partial class Wand
    {
        public int WandId { get; set; }

        public string CoreMaterial { get; set; } = null!;

        public string Wood { get; set; } = null!;

        public decimal Length { get; set; }

        public decimal Price { get; set; }

        public int WizardId { get; set; }

        public virtual Wizard Wizard { get; set; } = null!;
    }
}