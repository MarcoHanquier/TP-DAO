using System;
using Microsoft.Data.SqlClient;
using LogEvents;

namespace Orm
{
    // Fournit des connexions ouvertes sur la base LocalDB DAO_Figures
    public static class DaoContext
    {
        
        private static readonly string _connectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=DAO_Figures;Trusted_Connection=True;";

        // Retourne une connexion déjà ouverte ou lève une exception en cas d'erreur
        public static SqlConnection GetOpenConnection()
        {
            var conn = new SqlConnection(_connectionString);

            try
            {
                conn.Open();
                LogManager.Instance.Push("DaoContext", "Connexion SQL ouverte");
                return conn;
            }
            catch (Exception ex)
            {
                LogManager.Instance.Push("DaoContext",
                    $"Erreur ouverture connexion SQL : {ex.Message}", LogLevel.Error);
                conn.Dispose();
                throw;
            }
        }
    }
}
