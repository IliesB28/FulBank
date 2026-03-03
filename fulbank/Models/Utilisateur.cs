using System;
using System.Collections.Generic;

namespace fulbank.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty; // Sera hashé
        public string Telephone { get; set; } = string.Empty;
        public DateTime DateCreation { get; set; }
        public DateTime DerniereConnexion { get; set; }
        public bool EstActif { get; set; }
        
        // Relations
        public List<CompteBancaire> Comptes { get; set; } = new List<CompteBancaire>();
        public PortefeuilleCrypto? PortefeuilleCrypto { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
