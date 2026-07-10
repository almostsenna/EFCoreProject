using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    [Keyless]
    public class WizardWandView
    {
        public string WizardName { get; set; } = null!;

        public string House { get; set; } = null!;

        public string? CoreMaterial { get; set; }
    }
}
