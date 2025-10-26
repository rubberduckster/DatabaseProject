using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseProject.Models
{
    internal class Character
    {
        public int CharacterID { get; set; }
        public string Name { get; set; }
        public int BirthYear { get; set; }
        public string Gender { get; set; }
        public int SpeciesID { get; set; }
        public int PlanetID { get; set; }
        public string SpeciesName { get; set; }
        public string PlanetName { get; set; }
    }
}
