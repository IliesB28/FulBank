using System;
using MySql.Data.MySqlClient;

namespace fulbank.Services
{
    /// <summary>
    /// Service de connexion à la base de données MySQL.
    /// Modifier la chaîne de connexion selon votre configuration.
    /// </summary>
    public static class DatabaseService
    {
        // ⚠️ MODIFIER SELON VOTRE CONFIGURATION MYSQL ⚠️
        private static string _connectionString = 
            "server=192.168.56.11;port=3306;database=fulbank;user=user;password=password;SslMode=Preferred;";

        public static string ConnectionString
        {
            get => _connectionString;
            set => _connectionString = value;
        }

        /// <summary>
        /// Obtenir une nouvelle connexion MySQL
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }

        /// <summary>
        /// Tester la connexion à la base de données
        /// </summary>
        public static bool TesterConnexion()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur de connexion MySQL: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Tester la connexion et retourner un message détaillé
        /// </summary>
        public static (bool success, string message) TesterConnexionDetaille()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return (true, $"Connexion réussie à MySQL (version {conn.ServerVersion})");
                }
            }
            catch (MySqlException ex)
            {
                return (false, $"Erreur MySQL [{ex.Number}]: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur de connexion: {ex.Message}");
            }
        }
    }
}
