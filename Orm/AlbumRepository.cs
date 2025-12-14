using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LogEvents;

namespace Orm
{
    // Couche ORM pour l'entité Album
    public class AlbumRepository
    {
        // Insère un album et retourne son Id
        public int InsertAlbum(string nom, float version = 1.0f)
        {
            using var conn = DaoContext.GetOpenConnection();

            try
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO Album (Nom, DateCreation, Version)
                      OUTPUT INSERTED.Id
                      VALUES (@Nom, @DateCreation, @Version)", conn);

                cmd.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = nom;
                cmd.Parameters.Add("@DateCreation", SqlDbType.DateTime).Value = DateTime.Now;
                cmd.Parameters.Add("@Version", SqlDbType.Real).Value = version;

                int id = (int)cmd.ExecuteScalar();

                LogManager.Instance.Push("AlbumRepository",
                    $"Album '{nom}' inséré (Id={id})");

                return id;
            }
            catch (Exception ex)
            {
                LogManager.Instance.Push("AlbumRepository",
                    $"Erreur InsertAlbum : {ex.Message}", LogLevel.Error);
                throw;
            }
        }

        // Retourne la liste des albums (Id + Nom)
        public List<(int Id, string Nom)> GetAlbums()
        {
            var result = new List<(int, string)>();

            using var conn = DaoContext.GetOpenConnection();
            using var cmd = new SqlCommand(
                @"SELECT Id, Nom FROM Album ORDER BY Nom", conn);

            try
            {
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    result.Add((rd.GetInt32(0), rd.GetString(1)));
                }

                LogManager.Instance.Push("AlbumRepository",
                    $"GetAlbums() : {result.Count} album(s) récupéré(s)");
            }
            catch (Exception ex)
            {
                LogManager.Instance.Push("AlbumRepository",
                    $"Erreur GetAlbums : {ex.Message}", LogLevel.Error);
                throw;
            }

            return result;
        }
    }
}
