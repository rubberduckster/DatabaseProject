using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseProject.Models
{
    internal class Starship
    {
        public int StarshipID { get; set; }
        public int CharacterID { get; set; }
        public string Name { get; set; }
        public string Model { get; set; }
    }
}
