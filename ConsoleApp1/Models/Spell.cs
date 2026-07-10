using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Spell
    {
        public int SpellId { get; set; }

        public string Name { get; set; } = null!;

        public string Type { get; set; } = null!;

        public virtual ICollection<Wizard> Wizards { get; set; } = new List<Wizard>();
    }
}
