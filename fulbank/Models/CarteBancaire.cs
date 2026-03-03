using System;

namespace fulbank.Models
{
    public enum TypeCarte
    {
        Visa,
        Mastercard,
        VisaPremium,
        MastercardGold
    }

    public class CarteBancaire
    {
        public int Id { get; set; }
        public string Numero { get; set; } = string.Empty;         // 16 chiffres
        public string TitulaireNom { get; set; } = string.Empty;    // NOM PRENOM sur la carte
        public DateTime DateExpiration { get; set; }
        public string CVV { get; set; } = string.Empty;             // 3 chiffres
        public TypeCarte Type { get; set; }
        public bool EstActive { get; set; }
        public DateTime DateCreation { get; set; }

        // Relations
        public int CompteId { get; set; }
        public CompteBancaire? Compte { get; set; }
        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        /// <summary>Numéro masqué : **** **** **** 1234</summary>
        public string NumeroMasque => Numero.Length >= 16
            ? $"**** **** **** {Numero[12..]}"
            : Numero;

        /// <summary>Numéro formaté : 1234 5678 9012 3456</summary>
        public string NumeroFormate => Numero.Length >= 16
            ? $"{Numero[..4]} {Numero[4..8]} {Numero[8..12]} {Numero[12..]}"
            : Numero;

        /// <summary>Date d'expiration formatée : MM/YY</summary>
        public string ExpirationFormatee => DateExpiration.ToString("MM/yy");

        /// <summary>Libellé du type de carte</summary>
        public string TypeLibelle => Type switch
        {
            TypeCarte.Visa => "VISA",
            TypeCarte.Mastercard => "MASTERCARD",
            TypeCarte.VisaPremium => "VISA PREMIUM",
            TypeCarte.MastercardGold => "MASTERCARD GOLD",
            _ => Type.ToString()
        };
    }
}
