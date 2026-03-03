using System;

namespace fulbank.Models
{
    public enum TypeTransaction
    {
        Virement,
        Depot,
        Retrait,
        AchatCrypto,
        VenteCrypto,
        EchangeCrypto
    }

    public enum StatutTransaction
    {
        EnAttente,
        Validee,
        Rejetee,
        Annulee
    }

    public class Transaction
    {
        public int Id { get; set; }
        public TypeTransaction Type { get; set; }
        public decimal Montant { get; set; }
        public string Devise { get; set; } = "EUR";
        public DateTime DateTransaction { get; set; }
        public StatutTransaction Statut { get; set; }
        public string? Description { get; set; }
        public string? CompteSource { get; set; }
        public string? CompteDestination { get; set; }
        public string? CryptomonnaieSource { get; set; }
        public string? CryptomonnaieDestination { get; set; }
        public decimal? TauxChange { get; set; }
        
        // Relations
        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }
        public int? BorneId { get; set; }
        public Borne? Borne { get; set; }
    }
}
