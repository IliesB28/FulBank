using System;
using System.Security.Cryptography;
using System.Text;
using fulbank.Models;

namespace fulbank.Services
{
    public class AuthenticationService
    {
        private static Utilisateur? _utilisateurConnecte;

        // Hash du mot de passe avec SHA256
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // Connexion utilisateur
        public bool Connexion(string email, string motDePasse)
        {
            string hashedPassword = HashPassword(motDePasse);
            
            // Simulation - Dans un vrai projet, vérification en base de données
            var utilisateur = DataService.GetUtilisateurByEmail(email);
            
            if (utilisateur != null && string.Equals(utilisateur.MotDePasse, hashedPassword, StringComparison.OrdinalIgnoreCase) && utilisateur.EstActif)
            {
                _utilisateurConnecte = utilisateur;
                utilisateur.DerniereConnexion = DateTime.Now;
                DataService.MettreAJourDerniereConnexion(utilisateur.Id);
                return true;
            }
            
            return false;
        }

        // Déconnexion
        public void Deconnexion()
        {
            _utilisateurConnecte = null;
        }

        // Obtenir l'utilisateur connecté
        public static Utilisateur? GetUtilisateurConnecte()
        {
            return _utilisateurConnecte;
        }

        // Vérifier si un utilisateur est connecté
        public static bool EstConnecte()
        {
            return _utilisateurConnecte != null;
        }

        // Inscription d'un nouvel utilisateur
        public (bool success, string message) Inscription(string nom, string prenom, string email, string telephone, string motDePasse)
        {
            // Vérifier si l'email existe déjà
            var existant = DataService.GetUtilisateurByEmail(email);
            if (existant != null)
            {
                return (false, "Cette adresse email est déjà utilisée.");
            }

            var nouvelUtilisateur = new Utilisateur
            {
                Id = DataService.GetNextUtilisateurId(),
                Nom = nom,
                Prenom = prenom,
                Email = email,
                Telephone = telephone,
                MotDePasse = HashPassword(motDePasse),
                DateCreation = DateTime.Now,
                DerniereConnexion = DateTime.Now,
                EstActif = true
            };

            try
            {
                bool ajout = DataService.AjouterUtilisateur(nouvelUtilisateur);
                if (ajout)
                    return (true, "Inscription réussie.");
                else
                    return (false, "Erreur lors de la création du compte.");
            }
            catch (Exception ex)
            {
                return (false, $"Erreur BDD: {ex.Message}");
            }
        }
    }
}
