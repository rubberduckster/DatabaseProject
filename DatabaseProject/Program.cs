using System.Data;
using System.Data.SqlClient;
using DatabaseProject.Models;
using DatabaseProject.Repository;

namespace StarWars
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====== STAR WARS DATABASE ======");
                Console.WriteLine("1. Manage Characters");
                Console.WriteLine("2. Manage Planets");
                Console.WriteLine("3. Manage Species");
                Console.WriteLine("4. Manage Starships");
                Console.WriteLine("0. Exit");
                Console.WriteLine("================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CharacterManagement();
                        break;
                    case "2":
                        PlanetManagement();
                        break;
                    case "3":
                        SpeciesManagement();
                        break;
                    case "4":
                        StarshipManagement();
                        break;
                    case "0":
                        return; // exit app
                    default:
                        Console.WriteLine("Invalid choice. Press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        public static void CharacterManagement()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====== CHARACTERS MANAGEMENT ======");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Back");
                Console.WriteLine("===================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateCharacterMenu();
                        break;
                    case "2":
                        GetCharactersMenu();
                        break;
                    case "3":
                        UpdateCharacter();
                        break;
                    case "4":
                        DeleteCharacter();
                        break;
                    case "0":
                        return; // back to main menu
                    default:
                        Console.WriteLine("Invalid choice, press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void GetCharactersMenu()
        {
            Console.Clear();
            Console.WriteLine("====== CHARACTER LIST ======\n");

            var characters = CharacterRepos.GetCharacters();

            foreach (var c in characters)
            {
                Console.WriteLine(
                    $"ID: {c.CharacterID}\n" +
                    $"Name: {c.Name}\n" +
                    $"Birth Year: {c.BirthYear}\n" +
                    $"Gender: {c.Gender}\n" +
                    $"Species: {c.SpeciesName}\n" +
                    $"Planet: {c.PlanetName}\n" +
                    "-----------------------------"
                );
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

        private static void CreateCharacterMenu()
        {
            {
                Console.Clear();
                Console.WriteLine("=== CREATE CHARACTER ===");

                Console.Write("Enter name: ");
                string name = Console.ReadLine();

                Console.Write("Enter birth year (number): ");
                string birthYearInput = Console.ReadLine();
                int birthYear;
                if (!int.TryParse(birthYearInput, out birthYear)) birthYear = 0;

                Console.Write("Enter gender: ");
                string gender = Console.ReadLine();

                // species list
                Console.WriteLine("\nAvailable Species:");
                var speciesList = SpeciesRepos.GetSpecies();
                foreach (var s in speciesList)
                {
                    Console.WriteLine($"{s.SpeciesID} | {s.Name}");
                }
                Console.Write("Choose Species ID: ");
                string speciesInput = Console.ReadLine();
                int speciesId;
                if (!int.TryParse(speciesInput, out speciesId)) speciesId = 0;

                // planet list
                Console.WriteLine("\nAvailable Planets:");
                var planetList = PlanetRepos.GetPlanets();
                foreach (var p in planetList)
                {
                    Console.WriteLine($"{p.PlanetID} | {p.Name}");
                }
                Console.Write("Choose Planet ID: ");
                string planetInput = Console.ReadLine();
                int planetId;
                if (!int.TryParse(planetInput, out planetId)) planetId = 0;

                // create object
                var character = new Character
                {
                    Name = name,
                    BirthYear = birthYear,
                    Gender = gender,
                    SpeciesID = speciesId,
                    PlanetID = planetId
                };

                // send to repo
                CharacterRepos.CreateCharacter(character);

                Console.WriteLine("\nCharacter created successfully!");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private static void UpdateCharacter()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE CHARACTER ===\n");

            // Step 1: show character list
            var characters = CharacterRepos.GetCharacters();
            foreach (var c in characters)
            {
                Console.WriteLine($"{c.CharacterID} | {c.Name}");
            }

            Console.Write("\nEnter Character ID to update: ");
            string idInput = Console.ReadLine();
            int charId;
            if (int.TryParse(idInput, out int parsedId))
            {
                charId = parsedId;
            }
            else
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            // Step 2: fetch the chosen character
            var character = CharacterRepos.GetCharacterById(charId);
            if (character == null)
            {
                Console.WriteLine("Character not found. Press any key...");
                Console.ReadKey();
                return;
            }

            // Step 3: ask for new values (press Enter to keep old)
            Console.WriteLine($"\nName ({character.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
            {
                character.Name = newName;
            }

            Console.WriteLine($"Birth Year ({character.BirthYear}): ");
            string newBirth = Console.ReadLine();
            int newBirthYear;
            if (int.TryParse(newBirth, out newBirthYear))
            {
                character.BirthYear = newBirthYear;
            }

            Console.WriteLine($"Gender ({character.Gender}): ");
            string newGender = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newGender))
            {
                character.Gender = newGender;
            }

            // Species
            Console.WriteLine("\nAvailable Species:");
            var speciesList = SpeciesRepos.GetSpecies();
            foreach (var s in speciesList)
            {
                Console.WriteLine($"{s.SpeciesID} | {s.Name}");
            }
            Console.WriteLine($"SpeciesID ({character.SpeciesID}): ");
            string speciesInput = Console.ReadLine();
            int speciesId;
            if (int.TryParse(speciesInput, out int sid))
            {
                speciesId = sid;
                character.SpeciesID = speciesId;
            }

            // Planets
            Console.WriteLine("\nAvailable Planets:");
            var planetList = PlanetRepos.GetPlanets();
            foreach (var p in planetList)
            {
                Console.WriteLine($"{p.PlanetID} | {p.Name}");
            }
            Console.WriteLine($"PlanetID ({character.PlanetID}): ");
            string planetInput = Console.ReadLine();
            int planetId;
            if (int.TryParse(planetInput, out int pid))
            {
                planetId = pid;
                character.PlanetID = planetId;
            }

            // Step 4: update in DB
            CharacterRepos.UpdateCharacter(character);

            Console.WriteLine("\nCharacter updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }


        private static void DeleteCharacter()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE CHARACTER ===\n");

            // Step 1: show character list
            var characters = CharacterRepos.GetCharacters();
            foreach (var c in characters)
            {
                Console.WriteLine($"{c.CharacterID} | {c.Name}");
            }

            Console.Write("\nEnter Character ID to delete: ");
            string idInput = Console.ReadLine();
            int charId;
            if (int.TryParse(idInput, out int parsedId))
            {
                charId = parsedId;
            }
            else
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            // Step 2: check if exists
            var character = CharacterRepos.GetCharacterById(charId);
            if (character == null)
            {
                Console.WriteLine("\n⚠️ Character not found in the database.");
                Console.WriteLine("Press any key to go back...");
                Console.ReadKey();
                return;
            }

            // Step 3: confirm
            Console.WriteLine($"\nAre you sure you want to delete '{character.Name}'? (y/n): ");
            string confirm = Console.ReadLine();
            if (confirm.ToLower() != "y")
            {
                Console.WriteLine("Deletion cancelled. Press any key...");
                Console.ReadKey();
                return;
            }

            // Step 4: delete
            CharacterRepos.DeleteCharacter(charId);

            Console.WriteLine("\nCharacter deleted successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void PlanetManagement()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====== PLANETS MANAGEMENT ======");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Back");
                Console.WriteLine("================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreatePlanetMenu();
                        break;
                    case "2":
                        GetPlanetsMenu();
                        break;
                    case "3":
                        UpdatePlanetMenu();
                        break;
                    case "4":
                        DeletePlanetMenu();
                        break;
                    case "0":
                        return; // back to main
                    default:
                        Console.WriteLine("Invalid choice, press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void GetPlanetsMenu()
        {
            Console.Clear();
            Console.WriteLine("====== PLANET LIST ======\n");

            var planets = PlanetRepos.GetPlanets();

            foreach (var p in planets)
            {
                Console.WriteLine(
                    $"ID: {p.PlanetID}\n" +
                    $"Name: {p.Name}\n" +
                    $"Climate: {p.Climate}\n" +
                    $"Terrain: {p.Terrain}\n" +
                    "-----------------------------"
                );
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

        private static void CreatePlanetMenu()
        {
            Console.Clear();
            Console.WriteLine("=== CREATE PLANET ===");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter climate: ");
            string climate = Console.ReadLine();

            Console.Write("Enter terrain: ");
            string terrain = Console.ReadLine();

            var planet = new Planet
            {
                Name = name,
                Climate = climate,
                Terrain = terrain
            };

            PlanetRepos.CreatePlanet(planet);

            Console.WriteLine("\nPlanet created successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void UpdatePlanetMenu()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE PLANET ===\n");

            var planets = PlanetRepos.GetPlanets();
            foreach (var p in planets)
            {
                Console.WriteLine($"{p.PlanetID} | {p.Name}");
            }

            Console.Write("\nEnter Planet ID to update: ");
            string idInput = Console.ReadLine();
            int planetId;
            if (!int.TryParse(idInput, out planetId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var planet = PlanetRepos.GetPlanetById(planetId);
            if (planet == null)
            {
                Console.WriteLine("Planet not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nName ({planet.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                planet.Name = newName;

            Console.WriteLine($"Climate ({planet.Climate}): ");
            string newClimate = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newClimate))
                planet.Climate = newClimate;

            Console.WriteLine($"Terrain ({planet.Terrain}): ");
            string newTerrain = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newTerrain))
                planet.Terrain = newTerrain;

            PlanetRepos.UpdatePlanet(planet);

            Console.WriteLine("\nPlanet updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void DeletePlanetMenu()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE PLANET ===\n");

            var planets = PlanetRepos.GetPlanets();
            foreach (var p in planets)
            {
                Console.WriteLine($"{p.PlanetID} | {p.Name}");
            }

            Console.Write("\nEnter Planet ID to delete: ");
            string idInput = Console.ReadLine();
            int planetId;
            if (!int.TryParse(idInput, out planetId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var planet = PlanetRepos.GetPlanetById(planetId);
            if (planet == null)
            {
                Console.WriteLine("Planet not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAre you sure you want to delete '{planet.Name}'? (y/n): ");
            string confirm = Console.ReadLine();
            if (confirm.ToLower() != "y")
            {
                Console.WriteLine("Deletion cancelled. Press any key...");
                Console.ReadKey();
                return;
            }

            PlanetRepos.DeletePlanet(planetId);

            Console.WriteLine("\nPlanet deleted successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void SpeciesManagement()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====== SPECIES MANAGEMENT ======");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Back");
                Console.WriteLine("================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateSpeciesMenu();
                        break;
                    case "2":
                        GetSpeciesMenu();
                        break;
                    case "3":
                        UpdateSpeciesMenu();
                        break;
                    case "4":
                        DeleteSpeciesMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice, press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void GetSpeciesMenu()
        {
            Console.Clear();
            Console.WriteLine("====== SPECIES LIST ======\n");

            var species = SpeciesRepos.GetSpecies();

            foreach (var s in species)
            {
                Console.WriteLine(
                    $"ID: {s.SpeciesID}\n" +
                    $"Name: {s.Name}\n" +
                    $"Language: {s.Language}\n" +
                    "-----------------------------"
                );
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

        private static void CreateSpeciesMenu()
        {
            Console.Clear();
            Console.WriteLine("=== CREATE SPECIES ===");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter language: ");
            string language = Console.ReadLine();

            var species = new Species
            {
                Name = name,
                Language = language
            };

            SpeciesRepos.CreateSpecies(species);

            Console.WriteLine("\nSpecies created successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void UpdateSpeciesMenu()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE SPECIES ===\n");

            var speciesList = SpeciesRepos.GetSpecies();
            foreach (var s in speciesList)
            {
                Console.WriteLine($"{s.SpeciesID} | {s.Name}");
            }

            Console.Write("\nEnter Species ID to update: ");
            string idInput = Console.ReadLine();
            int speciesId;
            if (!int.TryParse(idInput, out speciesId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var species = SpeciesRepos.GetSpeciesById(speciesId);
            if (species == null)
            {
                Console.WriteLine("Species not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nName ({species.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                species.Name = newName;

            Console.WriteLine($"Language ({species.Language}): ");
            string newLanguage = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLanguage))
                species.Language = newLanguage;

            SpeciesRepos.UpdateSpecies(species);

            Console.WriteLine("\nSpecies updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void DeleteSpeciesMenu()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE SPECIES ===\n");

            var speciesList = SpeciesRepos.GetSpecies();
            foreach (var s in speciesList)
            {
                Console.WriteLine($"{s.SpeciesID} | {s.Name}");
            }

            Console.Write("\nEnter Species ID to delete: ");
            string idInput = Console.ReadLine();
            int speciesId;
            if (!int.TryParse(idInput, out speciesId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var species = SpeciesRepos.GetSpeciesById(speciesId);
            if (species == null)
            {
                Console.WriteLine("Species not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAre you sure you want to delete '{species.Name}'? (y/n): ");
            string confirm = Console.ReadLine();
            if (confirm.ToLower() != "y")
            {
                Console.WriteLine("Deletion cancelled. Press any key...");
                Console.ReadKey();
                return;
            }

            SpeciesRepos.DeleteSpecies(speciesId);

            Console.WriteLine("\nSpecies deleted successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }



        private static void StarshipManagement()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("====== STARSHIP MANAGEMENT ======");
                Console.WriteLine("1. Create");
                Console.WriteLine("2. Read");
                Console.WriteLine("3. Update");
                Console.WriteLine("4. Delete");
                Console.WriteLine("0. Back");
                Console.WriteLine("================================");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateStarshipMenu();
                        break;
                    case "2":
                        GetStarshipsMenu();
                        break;
                    case "3":
                        UpdateStarshipMenu();
                        break;
                    case "4":
                        DeleteStarshipMenu();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice, press any key...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void GetStarshipsMenu()
        {
            Console.Clear();
            Console.WriteLine("====== STARSHIP LIST ======\n");

            var starships = StarshipRepos.GetStarships();

            foreach (var s in starships)
            {
                Console.WriteLine(
                    $"ID: {s.StarshipID}\n" +
                    $"Name: {s.Name}\n" +
                    $"Model: {s.Model}\n" +
                    $"CharacterID: {s.CharacterID}\n" + // optional: show pilot/owner
                    "-----------------------------"
                );
            }

            Console.WriteLine("\nPress any key to go back...");
            Console.ReadKey();
        }

        private static void CreateStarshipMenu()
        {
            Console.Clear();
            Console.WriteLine("=== CREATE STARSHIP ===");

            Console.Write("Enter name: ");
            string name = Console.ReadLine();

            Console.Write("Enter model: ");
            string model = Console.ReadLine();

            Console.WriteLine("\nAvailable Characters:");
            var characters = CharacterRepos.GetCharacters();
            foreach (var c in characters)
            {
                Console.WriteLine($"{c.CharacterID} | {c.Name}");
            }
            Console.Write("Choose Character ID (0 if none): ");
            string charInput = Console.ReadLine();
            int charId;
            if (!int.TryParse(charInput, out charId)) charId = 0;

            var starship = new Starship
            {
                Name = name,
                Model = model,
                CharacterID = charId
            };

            StarshipRepos.CreateStarship(starship);

            Console.WriteLine("\nStarship created successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void UpdateStarshipMenu()
        {
            Console.Clear();
            Console.WriteLine("=== UPDATE STARSHIP ===\n");

            var starships = StarshipRepos.GetStarships();
            foreach (var s in starships)
            {
                Console.WriteLine($"{s.StarshipID} | {s.Name}");
            }

            Console.Write("\nEnter Starship ID to update: ");
            string idInput = Console.ReadLine();
            int starshipId;
            if (!int.TryParse(idInput, out starshipId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var starship = StarshipRepos.GetStarshipById(starshipId);
            if (starship == null)
            {
                Console.WriteLine("Starship not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nName ({starship.Name}): ");
            string newName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newName))
                starship.Name = newName;

            Console.WriteLine($"Model ({starship.Model}): ");
            string newModel = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newModel))
                starship.Model = newModel;

            Console.WriteLine($"\nCurrent CharacterID ({starship.CharacterID}): ");
            Console.WriteLine("Available Characters:");
            var characters = CharacterRepos.GetCharacters();
            foreach (var c in characters)
            {
                Console.WriteLine($"{c.CharacterID} | {c.Name}");
            }
            Console.Write("Choose new Character ID (Enter to keep): ");
            string charInput = Console.ReadLine();
            if (int.TryParse(charInput, out int newCharId))
                starship.CharacterID = newCharId;

            StarshipRepos.UpdateStarship(starship);

            Console.WriteLine("\nStarship updated successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        private static void DeleteStarshipMenu()
        {
            Console.Clear();
            Console.WriteLine("=== DELETE STARSHIP ===\n");

            var starships = StarshipRepos.GetStarships();
            foreach (var s in starships)
            {
                Console.WriteLine($"{s.StarshipID} | {s.Name}");
            }

            Console.Write("\nEnter Starship ID to delete: ");
            string idInput = Console.ReadLine();
            int starshipId;
            if (!int.TryParse(idInput, out starshipId))
            {
                Console.WriteLine("Invalid ID. Press any key...");
                Console.ReadKey();
                return;
            }

            var starship = StarshipRepos.GetStarshipById(starshipId);
            if (starship == null)
            {
                Console.WriteLine("Starship not found. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\nAre you sure you want to delete '{starship.Name}'? (y/n): ");
            string confirm = Console.ReadLine();
            if (confirm.ToLower() != "y")
            {
                Console.WriteLine("Deletion cancelled. Press any key...");
                Console.ReadKey();
                return;
            }

            StarshipRepos.DeleteStarship(starshipId);

            Console.WriteLine("\nStarship deleted successfully!");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
    }
}
