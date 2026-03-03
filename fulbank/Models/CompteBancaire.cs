using System;

namespace fulbank.Models
{
    public enum TypeCompte
    {
        Courant,
        Epargne,
        LivretA,
        LivretJeune,
        PEL,
        Entreprise
    }

    public class CompteBancaire
    {
        public int Id { get; set; }
        public string IBAN { get; set; } = string.Empty;
        public string BIC { get; set; } = string.Empty;
        public TypeCompte Type { get; set; }
        public decimal Solde { get; set; }
        public string Devise { get; set; } = "EUR";
        public DateTime DateOuverture { get; set; }
        public bool EstActif { get; set; }
        
        // Relations
        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }

        /// <summary>Libellé lisible du type de compte</summary>
        public string TypeLibelle => Type switch
        {
            TypeCompte.Courant => "Compte Courant",
            TypeCompte.Epargne => "Épargne",
            TypeCompte.LivretA => "Livret A",
            TypeCompte.LivretJeune => "Livret Jeune",
            TypeCompte.PEL => "PEL",
            TypeCompte.Entreprise => "Entreprise",
            _ => Type.ToString()
        };
    }
}
