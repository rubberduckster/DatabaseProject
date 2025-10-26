using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DatabaseProject.Models;

namespace DatabaseProject.Repository
{
    internal class StarshipRepos
    {
        // Get all starships
        public static List<Starship> GetStarships()
        {
            var starships = new List<Starship>();

            using (SqlDataReader reader = Database.QueryDataReader("SELECT * FROM Starships"))
            {
                while (reader.Read())
                {
                    starships.Add(new Starship
                    {
                        StarshipID = Convert.ToInt32(reader["StarshipID"]),
                        CharacterID = Convert.ToInt32(reader["CharacterID"]),
                        Name = reader["Name"].ToString(),
                        Model = reader["Model"].ToString()
                    });
                }
            }

            return starships;
        }

        // Get starship by ID
        public static Starship GetStarshipById(int id)
        {
            Starship starship = null;

            using (SqlDataReader reader = Database.QueryDataReader($"SELECT * FROM Starships WHERE StarshipID = {id}"))
            {
                if (reader.Read())
                {
                    starship = new Starship
                    {
                        StarshipID = Convert.ToInt32(reader["StarshipID"]),
                        CharacterID = Convert.ToInt32(reader["CharacterID"]),
                        Name = reader["Name"].ToString(),
                        Model = reader["Model"].ToString()
                    };
                }
            }

            return starship;
        }

        public static void CreateStarship(Starship starship)
        {
            string sql = $"INSERT INTO Starships (CharacterID, Name, Model) " +
                         $"VALUES ({starship.CharacterID}, '{starship.Name}', '{starship.Model}')";

            Database.QueryDataManipulation(sql);
        }

        public static void UpdateStarship(Starship starship)
        {
            string sql = $"UPDATE Starships " +
                         $"SET CharacterID = {starship.CharacterID}, " +
                         $"Name = '{starship.Name}', " +
                         $"Model = '{starship.Model}' " +
                         $"WHERE StarshipID = {starship.StarshipID}";

            Database.QueryDataManipulation(sql);
        }

        public static void DeleteStarship(int id)
        {
            string sql = $"DELETE FROM Starships WHERE StarshipID = {id}";
            Database.QueryDataManipulation(sql);
        }
    }
}
