using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DatabaseProject.Models;

namespace DatabaseProject.Repository
{
    internal class SpeciesRepos
    {
        // Get all species
        public static List<Species> GetSpecies()
        {
            var speciesList = new List<Species>();

            using (SqlDataReader reader = Database.QueryDataReader("SELECT * FROM Species"))
            {
                while (reader.Read())
                {
                    speciesList.Add(new Species
                    {
                        SpeciesID = Convert.ToInt32(reader["SpeciesID"]),
                        Name = reader["Name"].ToString(),
                        Language = reader["Language"].ToString()
                    });
                }
            }

            return speciesList;
        }

        // Get species by ID
        public static Species GetSpeciesById(int id)
        {
            Species species = null;

            using (SqlDataReader reader = Database.QueryDataReader($"SELECT * FROM Species WHERE SpeciesID = {id}"))
            {
                if (reader.Read())
                {
                    species = new Species
                    {
                        SpeciesID = Convert.ToInt32(reader["SpeciesID"]),
                        Name = reader["Name"].ToString(),
                        Language = reader["Language"].ToString()
                    };
                }
            }

            return species;
        }

        public static void CreateSpecies(Species species)
        {
            string sql = $"INSERT INTO Species (Name, Language) " +
                         $"VALUES ('{species.Name}', '{species.Language}')";

            Database.QueryDataManipulation(sql);
        }

        public static void UpdateSpecies(Species species)
        {
            string sql = $"UPDATE Species " +
                         $"SET Name = '{species.Name}', " +
                         $"Language = '{species.Language}' " +
                         $"WHERE SpeciesID = {species.SpeciesID}";

            Database.QueryDataManipulation(sql);
        }

        public static void DeleteSpecies(int id)
        {
            string sql = $"DELETE FROM Species WHERE SpeciesID = {id}";
            Database.QueryDataManipulation(sql);
        }
    }
}
