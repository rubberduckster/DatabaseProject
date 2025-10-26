using DatabaseProject.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseProject.Repository
{
    internal class PlanetRepos
    {
        public static List<Planet> GetPlanets()
        {
            var planets = new List<Planet>();

            using (SqlDataReader reader = Database.QueryDataReader("SELECT * FROM Planets"))
            {
                while (reader.Read())
                {
                    planets.Add(new Planet
                    {
                        PlanetID = Convert.ToInt32(reader["PlanetID"]),
                        Name = reader["Name"].ToString(),
                        Climate = reader["Climate"].ToString(),
                        Terrain = reader["Terrain"].ToString()
                    });
                }
            }

            return planets;
        }

        public static Planet GetPlanetById(int id)
        {
            Planet planet = null;

            using (SqlDataReader reader = Database.QueryDataReader($"SELECT * FROM Planets WHERE PlanetID = {id}"))
            {
                if (reader.Read())
                {
                    planet = new Planet
                    {
                        PlanetID = Convert.ToInt32(reader["PlanetID"]),
                        Name = reader["Name"].ToString(),
                        Climate = reader["Climate"].ToString(),
                        Terrain = reader["Terrain"].ToString()
                    };
                }
            }

            return planet;
        }

        public static void CreatePlanet(Planet planet)
        {
            string sql = $"INSERT INTO Planets (Name, Climate, Terrain) " +
                         $"VALUES ('{planet.Name}', '{planet.Climate}', '{planet.Terrain}')";
            Database.QueryDataManipulation(sql);
        }

        public static void UpdatePlanet(Planet planet)
        {
            string sql = $"UPDATE Planets SET " +
                         $"Name = '{planet.Name}', " +
                         $"Climate = '{planet.Climate}', " +
                         $"Terrain = '{planet.Terrain}' " +
                         $"WHERE PlanetID = {planet.PlanetID}";
            Database.QueryDataManipulation(sql);
        }

        public static void DeletePlanet(int id)
        {
            string sql = $"DELETE FROM Planets WHERE PlanetID = {id}";
            Database.QueryDataManipulation(sql);
        }
    }
}
