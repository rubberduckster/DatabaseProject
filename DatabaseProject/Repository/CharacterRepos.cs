using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseProject.Models;

namespace DatabaseProject.Repository
{
    internal class CharacterRepos
    {
        // Get all characters
        public static List<Character> GetCharacters()
        {
            var characters = new List<Character>();

            string sql = @"SELECT c.CharacterID, c.Name, c.BirthYear, c.Gender,
                          s.Name AS SpeciesName,
                          p.Name AS PlanetName
                   FROM Characters c
                   LEFT JOIN Species s ON c.SpeciesID = s.SpeciesID
                   LEFT JOIN Planets p ON c.PlanetID = p.PlanetID";

            using (SqlDataReader reader = Database.QueryDataReader(sql))
            {
                while (reader.Read())
                {
                    int birthYear;
                    if (reader["BirthYear"] == DBNull.Value)
                    {
                        birthYear = 0;
                    }
                    else
                    {
                        birthYear = Convert.ToInt32(reader["BirthYear"]);
                    }

                    string speciesName;
                    if (reader["SpeciesName"] == DBNull.Value)
                    {
                        speciesName = "Unknown";
                    }
                    else
                    {
                        speciesName = reader["SpeciesName"].ToString();
                    }

                    string planetName;
                    if (reader["PlanetName"] == DBNull.Value)
                    {
                        planetName = "Unknown";
                    }
                    else
                    {
                        planetName = reader["PlanetName"].ToString();
                    }

                    characters.Add(new Character
                    {
                        CharacterID = Convert.ToInt32(reader["CharacterID"]),
                        Name = reader["Name"].ToString(),
                        BirthYear = birthYear,
                        Gender = reader["Gender"].ToString(),
                        SpeciesName = speciesName,
                        PlanetName = planetName
                    });
                }
            }

            return characters;
        }


        // Get character by ID
        public static Character GetCharacterById(int id)
        {
            Character character = null;

            using (SqlDataReader reader = Database.QueryDataReader($"SELECT * FROM Characters WHERE CharacterID = {id}"))
            {
                if (reader.Read())
                {
                    int birthYear;
                    if (reader["BirthYear"] == DBNull.Value)
                    {
                        birthYear = 0;
                    }
                    else
                    {
                        birthYear = Convert.ToInt32(reader["BirthYear"]);
                    }

                    int speciesId;
                    if (reader["SpeciesID"] == DBNull.Value)
                    {
                        speciesId = 0;
                    }
                    else
                    {
                        speciesId = Convert.ToInt32(reader["SpeciesID"]);
                    }

                    int planetId;
                    if (reader["PlanetID"] == DBNull.Value)
                    {
                        planetId = 0;
                    }
                    else
                    {
                        planetId = Convert.ToInt32(reader["PlanetID"]);
                    }

                    character = new Character
                    {
                        CharacterID = Convert.ToInt32(reader["CharacterID"]),
                        Name = reader["Name"].ToString(),
                        BirthYear = birthYear,
                        Gender = reader["Gender"].ToString(),
                        SpeciesID = speciesId,
                        PlanetID = planetId
                    };
                }
            }

            return character;
        }



        public static void CreateCharacter(Character character)
        {
            string sql = $"INSERT INTO Characters (Name, BirthYear, Gender, SpeciesID, PlanetID) " +
                         $"VALUES ('{character.Name}', {character.BirthYear}, '{character.Gender}', {character.SpeciesID}, {character.PlanetID})";

            Database.QueryDataManipulation(sql);
        }

        public static void UpdateCharacter(Character character)
        {
            string sql = $"UPDATE Characters " +
                         $"SET Name = '{character.Name}', " +
                         $"BirthYear = {character.BirthYear}, " +
                         $"Gender = '{character.Gender}', " +
                         $"SpeciesID = {character.SpeciesID}, " +
                         $"PlanetID = {character.PlanetID} " +
                         $"WHERE CharacterID = {character.CharacterID}";

            Database.QueryDataManipulation(sql);
        }
        public static void DeleteCharacter(int id)
        {
            string sql = $"DELETE FROM Characters WHERE CharacterID = {id}";
            Database.QueryDataManipulation(sql);
        }

    }
}
