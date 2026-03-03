using System;
using System.Collections.Generic;
using System.Linq;
using MySql.Data.MySqlClient;
using fulbank.Models;

namespace fulbank.Services
{
    /// <summary>
    /// Service d'accès aux données via MySQL.
    /// Toutes les opérations CRUD passent par la base de données.
    /// </summary>
    public static class DataService
    {
        // ================================================================
        //  UTILISATEURS
        // ================================================================

        public static Utilisateur? GetUtilisateurByEmail(string email)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    @"SELECT Id, Nom, Prenom, Email, MotDePasse, Telephone, 
                             DateCreation, DerniereConnexion, EstActif 
                      FROM Utilisateurs WHERE Email = @email", conn);
                cmd.Parameters.AddWithValue("@email", email);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Utilisateur
                    {
                        Id = reader.GetInt32("Id"),
                        Nom = reader.GetString("Nom"),
                        Prenom = reader.GetString("Prenom"),
                        Email = reader.GetString("Email"),
                        MotDePasse = reader.GetString("MotDePasse"),
                        Telephone = reader.IsDBNull(reader.GetOrdinal("Telephone")) ? "" : reader.GetString("Telephone"),
                        DateCreation = reader.GetDateTime("DateCreation"),
                        DerniereConnexion = reader.IsDBNull(reader.GetOrdinal("DerniereConnexion"))
                            ? DateTime.Now : reader.GetDateTime("DerniereConnexion"),
                        EstActif = reader.GetBoolean("EstActif")
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetUtilisateurByEmail: {ex.Message}");
            }
            return null;
        }

        public static int GetNextUtilisateurId()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand("SELECT COALESCE(MAX(Id), 0) + 1 FROM Utilisateurs", conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 1; }
        }

        public static bool AjouterUtilisateur(Utilisateur utilisateur)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                using var tx = conn.BeginTransaction();
                try
                {
                    // 1. Insérer l'utilisateur
                    var cmd = new MySqlCommand(@"
                        INSERT INTO Utilisateurs 
                            (Nom, Prenom, Email, MotDePasse, Telephone, DateCreation, DerniereConnexion, EstActif)
                        VALUES 
                            (@nom, @prenom, @email, @mdp, @tel, @dateCreation, @derniereConnexion, @estActif)", conn, tx);

                    cmd.Parameters.AddWithValue("@nom", utilisateur.Nom);
                    cmd.Parameters.AddWithValue("@prenom", utilisateur.Prenom);
                    cmd.Parameters.AddWithValue("@email", utilisateur.Email);
                    cmd.Parameters.AddWithValue("@mdp", utilisateur.MotDePasse);
                    cmd.Parameters.AddWithValue("@tel", utilisateur.Telephone);
                    cmd.Parameters.AddWithValue("@dateCreation", utilisateur.DateCreation);
                    cmd.Parameters.AddWithValue("@derniereConnexion", utilisateur.DerniereConnexion);
                    cmd.Parameters.AddWithValue("@estActif", utilisateur.EstActif);
                    cmd.ExecuteNonQuery();
                    utilisateur.Id = (int)cmd.LastInsertedId;

                    // 2. Créer automatiquement un compte courant
                    string iban = GenererIBAN();
                    var cmdCompte = new MySqlCommand(@"
                        INSERT INTO CompteBancaires 
                            (IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId)
                        VALUES 
                            (@iban, 0, 0, 'EUR', @dateOuverture, 1, @userId)", conn, tx);

                    cmdCompte.Parameters.AddWithValue("@iban", iban);
                    cmdCompte.Parameters.AddWithValue("@dateOuverture", DateTime.Now);
                    cmdCompte.Parameters.AddWithValue("@userId", utilisateur.Id);
                    cmdCompte.ExecuteNonQuery();

                    // 3. Créer automatiquement un portefeuille crypto
                    var cmdPortefeuille = new MySqlCommand(@"
                        INSERT INTO PortefeuillesCrypto 
                            (SoldeBTC, SoldeETH, SoldeUSDT, SoldeBNB, DateCreation, DerniereMiseAJour, UtilisateurId)
                        VALUES 
                            (0, 0, 0, 0, @dateCreation, @dateMaj, @userId)", conn, tx);

                    cmdPortefeuille.Parameters.AddWithValue("@dateCreation", DateTime.Now);
                    cmdPortefeuille.Parameters.AddWithValue("@dateMaj", DateTime.Now);
                    cmdPortefeuille.Parameters.AddWithValue("@userId", utilisateur.Id);
                    cmdPortefeuille.ExecuteNonQuery();

                    tx.Commit();
                    return true;
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur AjouterUtilisateur: {ex.Message}");
                throw; // Remonter l'exception pour diagnostic
            }
        }

        public static void MettreAJourDerniereConnexion(int utilisateurId)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    "UPDATE Utilisateurs SET DerniereConnexion = @date WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@id", utilisateurId);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur MettreAJourDerniereConnexion: {ex.Message}");
            }
        }

        // ================================================================
        //  COMPTES BANCAIRES
        // ================================================================

        public static List<CompteBancaire> GetComptesUtilisateur(int utilisateurId)
        {
            var comptes = new List<CompteBancaire>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    @"SELECT Id, IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId 
                      FROM CompteBancaires 
                      WHERE UtilisateurId = @userId AND EstActif = 1", conn);
                cmd.Parameters.AddWithValue("@userId", utilisateurId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comptes.Add(MapCompteBancaire(reader));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetComptesUtilisateur: {ex.Message}");
            }
            return comptes;
        }

        public static int GetNextCompteId()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand("SELECT COALESCE(MAX(Id), 0) + 1 FROM CompteBancaires", conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 1; }
        }

        public static CompteBancaire? GetCompteById(int id)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    @"SELECT Id, IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId 
                      FROM CompteBancaires WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapCompteBancaire(reader);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCompteById: {ex.Message}");
            }
            return null;
        }

        public static CompteBancaire? GetCompteByIBAN(string iban)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    @"SELECT Id, IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId 
                      FROM CompteBancaires WHERE IBAN = @iban", conn);
                cmd.Parameters.AddWithValue("@iban", iban);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapCompteBancaire(reader);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCompteByIBAN: {ex.Message}");
            }
            return null;
        }

        public static bool MettreAJourSoldeCompte(int compteId, decimal nouveauSolde)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    "UPDATE CompteBancaires SET Solde = @solde WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@solde", nouveauSolde);
                cmd.Parameters.AddWithValue("@id", compteId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur MettreAJourSoldeCompte: {ex.Message}");
                return false;
            }
        }

        private static CompteBancaire MapCompteBancaire(MySqlDataReader reader)
        {
            return new CompteBancaire
            {
                Id = reader.GetInt32("Id"),
                IBAN = reader.GetString("IBAN"),
                BIC = "FULBFRPPXXX",
                Type = IntToTypeCompte(reader.GetInt32("Type")),
                Solde = reader.GetDecimal("Solde"),
                Devise = reader.GetString("Devise"),
                DateOuverture = reader.GetDateTime("DateOuverture"),
                EstActif = reader.GetBoolean("EstActif"),
                UtilisateurId = reader.GetInt32("UtilisateurId")
            };
        }

        private static TypeCompte IntToTypeCompte(int val) => val switch
        {
            0 => TypeCompte.Courant,
            1 => TypeCompte.Epargne,
            2 => TypeCompte.LivretA,
            3 => TypeCompte.LivretJeune,
            4 => TypeCompte.PEL,
            5 => TypeCompte.Entreprise,
            _ => TypeCompte.Courant
        };

        private static int TypeCompteToInt(TypeCompte t) => t switch
        {
            TypeCompte.Courant => 0,
            TypeCompte.Epargne => 1,
            TypeCompte.LivretA => 2,
            TypeCompte.LivretJeune => 3,
            TypeCompte.PEL => 4,
            TypeCompte.Entreprise => 5,
            _ => 0
        };

        private static TypeTransaction IntToTypeTransaction(int val) => val switch
        {
            0 => TypeTransaction.Virement,
            1 => TypeTransaction.Depot,
            2 => TypeTransaction.Retrait,
            3 => TypeTransaction.AchatCrypto,
            4 => TypeTransaction.VenteCrypto,
            5 => TypeTransaction.EchangeCrypto,
            _ => TypeTransaction.Virement
        };

        private static int TypeTransactionToInt(TypeTransaction t) => t switch
        {
            TypeTransaction.Virement => 0,
            TypeTransaction.Depot => 1,
            TypeTransaction.Retrait => 2,
            TypeTransaction.AchatCrypto => 3,
            TypeTransaction.VenteCrypto => 4,
            TypeTransaction.EchangeCrypto => 5,
            _ => 0
        };

        private static StatutTransaction IntToStatutTransaction(int val) => val switch
        {
            0 => StatutTransaction.EnAttente,
            1 => StatutTransaction.Validee,
            2 => StatutTransaction.Rejetee,
            3 => StatutTransaction.Annulee,
            _ => StatutTransaction.EnAttente
        };

        private static int StatutTransactionToInt(StatutTransaction s) => s switch
        {
            StatutTransaction.EnAttente => 0,
            StatutTransaction.Validee => 1,
            StatutTransaction.Rejetee => 2,
            StatutTransaction.Annulee => 3,
            _ => 0
        };

        // ================================================================
        //  PORTEFEUILLE CRYPTO
        // ================================================================

        public static PortefeuilleCrypto? GetPortefeuilleUtilisateur(int utilisateurId)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    @"SELECT Id, SoldeBTC, SoldeETH, SoldeUSDT, SoldeBNB, 
                             DateCreation, DerniereMiseAJour, UtilisateurId 
                      FROM PortefeuillesCrypto WHERE UtilisateurId = @userId", conn);
                cmd.Parameters.AddWithValue("@userId", utilisateurId);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new PortefeuilleCrypto
                    {
                        Id = reader.GetInt32("Id"),
                        SoldeBTC = reader.GetDecimal("SoldeBTC"),
                        SoldeETH = reader.GetDecimal("SoldeETH"),
                        SoldeUSDT = reader.GetDecimal("SoldeUSDT"),
                        SoldeBNB = reader.GetDecimal("SoldeBNB"),
                        DateCreation = reader.GetDateTime("DateCreation"),
                        DerniereMiseAJour = reader.GetDateTime("DerniereMiseAJour"),
                        UtilisateurId = reader.GetInt32("UtilisateurId")
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetPortefeuilleUtilisateur: {ex.Message}");
            }
            return null;
        }

        public static int GetNextPortefeuilleId()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand("SELECT COALESCE(MAX(Id), 0) + 1 FROM PortefeuillesCrypto", conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 1; }
        }

        public static bool MettreAJourPortefeuille(PortefeuilleCrypto portefeuille)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    UPDATE PortefeuillesCrypto 
                    SET SoldeBTC = @btc, SoldeETH = @eth, SoldeUSDT = @usdt, SoldeBNB = @bnb, 
                        DerniereMiseAJour = @dateMaj 
                    WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@btc", portefeuille.SoldeBTC);
                cmd.Parameters.AddWithValue("@eth", portefeuille.SoldeETH);
                cmd.Parameters.AddWithValue("@usdt", portefeuille.SoldeUSDT);
                cmd.Parameters.AddWithValue("@bnb", portefeuille.SoldeBNB);
                cmd.Parameters.AddWithValue("@dateMaj", portefeuille.DerniereMiseAJour);
                cmd.Parameters.AddWithValue("@id", portefeuille.Id);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur MettreAJourPortefeuille: {ex.Message}");
                return false;
            }
        }

        // ================================================================
        //  TRANSACTIONS
        // ================================================================

        public static List<Transaction> GetTransactionsUtilisateur(int utilisateurId)
        {
            var transactions = new List<Transaction>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Type, Montant, Devise, DateTransaction, Statut,
                           Description, CompteSource, CompteDestination,
                           CryptomonnaieSource, CryptomonnaieDestination, TauxChange,
                           UtilisateurId, BorneId
                    FROM Transactions
                    WHERE UtilisateurId = @userId
                    ORDER BY DateTransaction DESC", conn);
                cmd.Parameters.AddWithValue("@userId", utilisateurId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    transactions.Add(new Transaction
                    {
                        Id = reader.GetInt32("Id"),
                        Type = IntToTypeTransaction(reader.GetInt32("Type")),
                        Montant = reader.GetDecimal("Montant"),
                        Devise = reader.GetString("Devise"),
                        DateTransaction = reader.GetDateTime("DateTransaction"),
                        Statut = IntToStatutTransaction(reader.GetInt32("Statut")),
                        Description = reader.IsDBNull(reader.GetOrdinal("Description"))
                            ? null : reader.GetString("Description"),
                        CompteSource = reader.IsDBNull(reader.GetOrdinal("CompteSource"))
                            ? null : reader.GetString("CompteSource"),
                        CompteDestination = reader.IsDBNull(reader.GetOrdinal("CompteDestination"))
                            ? null : reader.GetString("CompteDestination"),
                        CryptomonnaieSource = reader.IsDBNull(reader.GetOrdinal("CryptomonnaieSource"))
                            ? null : reader.GetString("CryptomonnaieSource"),
                        CryptomonnaieDestination = reader.IsDBNull(reader.GetOrdinal("CryptomonnaieDestination"))
                            ? null : reader.GetString("CryptomonnaieDestination"),
                        TauxChange = reader.IsDBNull(reader.GetOrdinal("TauxChange"))
                            ? null : reader.GetDecimal("TauxChange"),
                        UtilisateurId = reader.GetInt32("UtilisateurId"),
                        BorneId = reader.IsDBNull(reader.GetOrdinal("BorneId"))
                            ? null : reader.GetInt32("BorneId")
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetTransactionsUtilisateur: {ex.Message}");
            }
            return transactions;
        }

        public static int GetNextTransactionId()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand("SELECT COALESCE(MAX(Id), 0) + 1 FROM Transactions", conn);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch { return 1; }
        }

        public static bool AjouterTransaction(Transaction transaction)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();

                var cmd = new MySqlCommand(@"
                    INSERT INTO Transactions 
                        (Type, Montant, Devise, DateTransaction, Statut, Description,
                         CompteSource, CompteDestination, CryptomonnaieSource, CryptomonnaieDestination,
                         TauxChange, UtilisateurId, BorneId)
                    VALUES 
                        (@type, @montant, @devise, @date, @statut, @desc,
                         @compteSource, @compteDest, @cryptoSource, @cryptoDest,
                         @taux, @userId, @borneId)", conn);

                cmd.Parameters.AddWithValue("@type", TypeTransactionToInt(transaction.Type));
                cmd.Parameters.AddWithValue("@montant", transaction.Montant);
                cmd.Parameters.AddWithValue("@devise", transaction.Devise);
                cmd.Parameters.AddWithValue("@date", transaction.DateTransaction);
                cmd.Parameters.AddWithValue("@statut", StatutTransactionToInt(transaction.Statut));
                cmd.Parameters.AddWithValue("@desc", (object?)transaction.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@compteSource", (object?)transaction.CompteSource ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@compteDest", (object?)transaction.CompteDestination ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cryptoSource", (object?)transaction.CryptomonnaieSource ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@cryptoDest", (object?)transaction.CryptomonnaieDestination ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@taux", (object?)transaction.TauxChange ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@userId", transaction.UtilisateurId);
                cmd.Parameters.AddWithValue("@borneId", (object?)transaction.BorneId ?? DBNull.Value);

                cmd.ExecuteNonQuery();
                transaction.Id = (int)cmd.LastInsertedId;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur AjouterTransaction: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Supprime tout l'historique de transactions d'un utilisateur de la base de données.
        /// </summary>
        public static (bool success, int count) SupprimerHistoriqueTransactions(int utilisateurId)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    "DELETE FROM Transactions WHERE UtilisateurId = @userId", conn);
                cmd.Parameters.AddWithValue("@userId", utilisateurId);
                int affected = cmd.ExecuteNonQuery();
                return (true, affected);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur SupprimerHistoriqueTransactions: {ex.Message}");
                return (false, 0);
            }
        }

        // ================================================================
        //  COURS CRYPTO
        // ================================================================

        public static List<Cours> GetCours()
        {
            // Priorité : API CoinGecko (temps réel)
            try
            {
                var task = Task.Run(() => CoinGeckoService.GetDetailedCoursAsync());
                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    var liveCoursData = task.Result;
                    if (liveCoursData != null && liveCoursData.Count > 0)
                    {
                        // Sauvegarder en BDD pour le fallback futur
                        foreach (var c in liveCoursData)
                            SaveCoursBDD(c);
                        return liveCoursData;
                    }
                }
            }
            catch { }

            // Fallback : BDD si l'API est inaccessible
            var coursBDD = GetCoursDepuisBDD();
            if (coursBDD.Count > 0)
                return coursBDD;

            return new List<Cours>();
        }

        public static List<Cours> GetCoursDepuisBDD()
        {
            var cours = new List<Cours>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h 
                    FROM Cours 
                    ORDER BY DateHeure DESC", conn);

                using var reader = cmd.ExecuteReader();
                var seen = new HashSet<string>();
                while (reader.Read())
                {
                    string crypto = reader.GetString("Cryptomonnaie");
                    if (!seen.Contains(crypto))
                    {
                        seen.Add(crypto);
                        cours.Add(MapCours(reader));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCours: {ex.Message}");
            }
            return cours;
        }

        public static Cours? GetCoursCrypto(string crypto)
        {
            // Priorité : API CoinGecko (temps réel)
            try
            {
                var task = Task.Run(() => CoinGeckoService.GetCryptoPriceAsync(crypto));
                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    var liveCours = task.Result;
                    if (liveCours != null)
                    {
                        SaveCoursBDD(liveCours);
                        return liveCours;
                    }
                }
            }
            catch { }

            // Fallback : BDD si l'API est inaccessible
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h 
                    FROM Cours 
                    WHERE Cryptomonnaie = @crypto 
                    ORDER BY DateHeure DESC LIMIT 1", conn);
                cmd.Parameters.AddWithValue("@crypto", crypto);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return MapCours(reader);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCoursCrypto: {ex.Message}");
            }
            return null;
        }

        private static void SaveCoursBDD(Cours cours)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    INSERT INTO Cours 
                        (Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h)
                    VALUES 
                        (@crypto, 'EUR', @taux, @date, @volume, @variation)", conn);
                cmd.Parameters.AddWithValue("@crypto", cours.Cryptomonnaie);
                cmd.Parameters.AddWithValue("@taux", cours.Taux);
                cmd.Parameters.AddWithValue("@date", cours.DateHeure);
                cmd.Parameters.AddWithValue("@volume", cours.Volume24h);
                cmd.Parameters.AddWithValue("@variation", cours.Variation24h);
                cmd.ExecuteNonQuery();
            }
            catch { }
        }

        public static void MettreAJourCours(string crypto, decimal nouveauTaux, decimal variation)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    INSERT INTO Cours 
                        (Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h)
                    VALUES 
                        (@crypto, 'EUR', @taux, @date, 0, @variation)", conn);
                cmd.Parameters.AddWithValue("@crypto", crypto);
                cmd.Parameters.AddWithValue("@taux", nouveauTaux);
                cmd.Parameters.AddWithValue("@date", DateTime.Now);
                cmd.Parameters.AddWithValue("@variation", variation);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur MettreAJourCours: {ex.Message}");
            }
        }

        private static Cours MapCours(MySqlDataReader reader)
        {
            return new Cours
            {
                Id = reader.GetInt32("Id"),
                Cryptomonnaie = reader.GetString("Cryptomonnaie"),
                DeviseReference = reader.GetString("DeviseReference"),
                Taux = reader.GetDecimal("Taux"),
                DateHeure = reader.GetDateTime("DateHeure"),
                Volume24h = reader.IsDBNull(reader.GetOrdinal("Volume24h"))
                    ? 0 : reader.GetDecimal("Volume24h"),
                Variation24h = reader.IsDBNull(reader.GetOrdinal("Variation24h"))
                    ? 0 : reader.GetDecimal("Variation24h")
            };
        }

        // ================================================================
        //  BORNES
        // ================================================================

        public static Borne? GetBorneActive()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Code, Localisation, Adresse, EstActive, 
                           DateInstallation, DerniereMaintenance 
                    FROM Bornes WHERE EstActive = 1 LIMIT 1", conn);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Borne
                    {
                        Id = reader.GetInt32("Id"),
                        Code = reader.GetString("Code"),
                        Localisation = reader.GetString("Localisation"),
                        Adresse = reader.IsDBNull(reader.GetOrdinal("Adresse"))
                            ? "" : reader.GetString("Adresse"),
                        EstActive = reader.GetBoolean("EstActive"),
                        DateInstallation = reader.GetDateTime("DateInstallation"),
                        DerniereMaintenance = reader.IsDBNull(reader.GetOrdinal("DerniereMaintenance"))
                            ? DateTime.Now : reader.GetDateTime("DerniereMaintenance")
                    };
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetBorneActive: {ex.Message}");
            }
            return null;
        }

        // ================================================================
        //  UTILITAIRES
        // ================================================================

        public static string GenererIBAN()
        {
            Random random = new Random();
            string numerique = "";
            for (int i = 0; i < 23; i++)
            {
                numerique += random.Next(0, 10).ToString();
            }
            return "FR76" + numerique;
        }

        // ================================================================
        //  COMPTES BANCAIRES - CRÉATION
        // ================================================================

        public static bool AjouterCompte(CompteBancaire compte)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    INSERT INTO CompteBancaires 
                        (IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId)
                    VALUES 
                        (@iban, @type, @solde, @devise, @dateOuverture, @estActif, @userId)", conn);
                cmd.Parameters.AddWithValue("@iban", compte.IBAN);
                cmd.Parameters.AddWithValue("@type", TypeCompteToInt(compte.Type));
                cmd.Parameters.AddWithValue("@solde", compte.Solde);
                cmd.Parameters.AddWithValue("@devise", compte.Devise);
                cmd.Parameters.AddWithValue("@dateOuverture", compte.DateOuverture);
                cmd.Parameters.AddWithValue("@estActif", compte.EstActif);
                cmd.Parameters.AddWithValue("@userId", compte.UtilisateurId);
                cmd.ExecuteNonQuery();
                compte.Id = (int)cmd.LastInsertedId;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur AjouterCompte: {ex.Message}");
                return false;
            }
        }

        // ================================================================
        //  CARTES BANCAIRES
        // ================================================================

        public static List<CarteBancaire> GetCartesUtilisateur(int utilisateurId)
        {
            var cartes = new List<CarteBancaire>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Numero, TitulaireNom, DateExpiration, CVV, Type, 
                           EstActive, DateCreation, CompteId, UtilisateurId
                    FROM CartesBancaires 
                    WHERE UtilisateurId = @userId AND EstActive = 1", conn);
                cmd.Parameters.AddWithValue("@userId", utilisateurId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cartes.Add(MapCarteBancaire(reader));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCartesUtilisateur: {ex.Message}");
            }
            return cartes;
        }

        public static List<CarteBancaire> GetCartesCompte(int compteId)
        {
            var cartes = new List<CarteBancaire>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Numero, TitulaireNom, DateExpiration, CVV, Type, 
                           EstActive, DateCreation, CompteId, UtilisateurId
                    FROM CartesBancaires 
                    WHERE CompteId = @compteId AND EstActive = 1", conn);
                cmd.Parameters.AddWithValue("@compteId", compteId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cartes.Add(MapCarteBancaire(reader));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetCartesCompte: {ex.Message}");
            }
            return cartes;
        }

        public static bool AjouterCarte(CarteBancaire carte)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    INSERT INTO CartesBancaires 
                        (Numero, TitulaireNom, DateExpiration, CVV, Type, EstActive, DateCreation, CompteId, UtilisateurId)
                    VALUES 
                        (@numero, @titulaire, @expiration, @cvv, @type, @estActive, @dateCreation, @compteId, @userId)", conn);
                cmd.Parameters.AddWithValue("@numero", carte.Numero);
                cmd.Parameters.AddWithValue("@titulaire", carte.TitulaireNom);
                cmd.Parameters.AddWithValue("@expiration", carte.DateExpiration);
                cmd.Parameters.AddWithValue("@cvv", carte.CVV);
                cmd.Parameters.AddWithValue("@type", (int)carte.Type);
                cmd.Parameters.AddWithValue("@estActive", carte.EstActive);
                cmd.Parameters.AddWithValue("@dateCreation", carte.DateCreation);
                cmd.Parameters.AddWithValue("@compteId", carte.CompteId);
                cmd.Parameters.AddWithValue("@userId", carte.UtilisateurId);
                cmd.ExecuteNonQuery();
                carte.Id = (int)cmd.LastInsertedId;
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur AjouterCarte: {ex.Message}");
                return false;
            }
        }

        public static bool SupprimerCarte(int carteId)
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(
                    "UPDATE CartesBancaires SET EstActive = 0 WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@id", carteId);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur SupprimerCarte: {ex.Message}");
                return false;
            }
        }

        private static CarteBancaire MapCarteBancaire(MySqlDataReader reader)
        {
            return new CarteBancaire
            {
                Id = reader.GetInt32("Id"),
                Numero = reader.GetString("Numero"),
                TitulaireNom = reader.GetString("TitulaireNom"),
                DateExpiration = reader.GetDateTime("DateExpiration"),
                CVV = reader.GetString("CVV"),
                Type = (TypeCarte)reader.GetInt32("Type"),
                EstActive = reader.GetBoolean("EstActive"),
                DateCreation = reader.GetDateTime("DateCreation"),
                CompteId = reader.GetInt32("CompteId"),
                UtilisateurId = reader.GetInt32("UtilisateurId")
            };
        }

        public static string GenererNumeroCarte()
        {
            var rng = new Random();
            string num = "4";
            for (int i = 1; i < 16; i++)
                num += rng.Next(0, 10).ToString();
            return num;
        }

        public static string GenererCVV()
        {
            var rng = new Random();
            return rng.Next(100, 999).ToString();
        }

        // ================================================================
        //  INITIALISATION DES TABLES
        // ================================================================

        /// <summary>
        /// Crée les tables manquantes dans la base (ex: CartesBancaires).
        /// À appeler au démarrage de l'application.
        /// </summary>
        public static void InitialiserTables()
        {
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();

                var cmd = new MySqlCommand(@"
                    CREATE TABLE IF NOT EXISTS CartesBancaires (
                        Id              INT             PRIMARY KEY AUTO_INCREMENT,
                        Numero          VARCHAR(16)     NOT NULL,
                        TitulaireNom    VARCHAR(100)    NOT NULL,
                        DateExpiration  DATETIME        NOT NULL,
                        CVV             VARCHAR(3)      NOT NULL,
                        Type            INT             NOT NULL DEFAULT 0,
                        EstActive       TINYINT(1)      NOT NULL DEFAULT 1,
                        DateCreation    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
                        CompteId        INT             NOT NULL,
                        UtilisateurId   INT             NOT NULL,
                        CONSTRAINT FK_CartesBancaires_Comptes
                            FOREIGN KEY (CompteId) REFERENCES CompteBancaires(Id)
                            ON DELETE CASCADE,
                        CONSTRAINT FK_CartesBancaires_Utilisateurs
                            FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
                            ON DELETE CASCADE
                    );", conn);
                cmd.ExecuteNonQuery();

                System.Diagnostics.Debug.WriteLine("Tables initialisées avec succès.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur InitialiserTables: {ex.Message}");
            }
        }

        // ================================================================
        //  HISTORIQUE DES COURS (POUR GRAPHIQUES)
        // ================================================================

        /// <summary>
        /// Récupère l'historique des cours d'une cryptomonnaie depuis la BDD.
        /// Retourne les entrées triées par date croissante.
        /// </summary>
        public static List<Cours> GetHistoriqueCours(string crypto, int limit = 100)
        {
            var cours = new List<Cours>();
            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                var cmd = new MySqlCommand(@"
                    SELECT Id, Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h 
                    FROM Cours 
                    WHERE Cryptomonnaie = @crypto 
                    ORDER BY DateHeure DESC
                    LIMIT @lim", conn);
                cmd.Parameters.AddWithValue("@crypto", crypto);
                cmd.Parameters.AddWithValue("@lim", limit);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cours.Add(MapCours(reader));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erreur GetHistoriqueCours: {ex.Message}");
            }
            cours.Reverse(); // Plus ancien en premier
            return cours;
        }

        /// <summary>
        /// Récupère les dernières variations pour toutes les cryptos.
        /// </summary>
        public static Dictionary<string, List<decimal>> GetMiniHistorique(int nbPoints = 20)
        {
            var result = new Dictionary<string, List<decimal>>();
            string[] cryptos = { "BTC", "ETH", "USDT", "BNB" };

            foreach (var crypto in cryptos)
            {
                var points = new List<decimal>();
                try
                {
                    using var conn = DatabaseService.GetConnection();
                    conn.Open();
                    var cmd = new MySqlCommand(@"
                        SELECT Taux FROM Cours 
                        WHERE Cryptomonnaie = @crypto 
                        ORDER BY DateHeure DESC 
                        LIMIT @lim", conn);
                    cmd.Parameters.AddWithValue("@crypto", crypto);
                    cmd.Parameters.AddWithValue("@lim", nbPoints);

                    using var reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        points.Add(reader.GetDecimal("Taux"));
                    }
                }
                catch { }
                points.Reverse();
                result[crypto] = points;
            }
            return result;
        }
    }
}
