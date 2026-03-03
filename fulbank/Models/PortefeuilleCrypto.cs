using System;
using System.Collections.Generic;

namespace fulbank.Models
{
    public class PortefeuilleCrypto
    {
        public int Id { get; set; }
        public decimal SoldeBTC { get; set; }
        public decimal SoldeETH { get; set; }
        public decimal SoldeUSDT { get; set; }
        public decimal SoldeBNB { get; set; }
        public DateTime DateCreation { get; set; }
        public DateTime DerniereMiseAJour { get; set; }
        
        // Relations
        public int UtilisateurId { get; set; }
        public Utilisateur? Utilisateur { get; set; }
        
        // Méthode pour calculer la valeur totale en EUR
        public decimal GetValeurTotaleEUR(Dictionary<string, decimal> cours)
        {
            decimal total = 0;
            if (cours.ContainsKey("BTC")) total += SoldeBTC * cours["BTC"];
            if (cours.ContainsKey("ETH")) total += SoldeETH * cours["ETH"];
            if (cours.ContainsKey("USDT")) total += SoldeUSDT * cours["USDT"];
            if (cours.ContainsKey("BNB")) total += SoldeBNB * cours["BNB"];
            return total;
        }
    }
}
