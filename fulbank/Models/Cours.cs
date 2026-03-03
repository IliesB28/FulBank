using System;

namespace fulbank.Models
{
    public class Cours
    {
        public int Id { get; set; }
        public string Cryptomonnaie { get; set; } = string.Empty;
        public string DeviseReference { get; set; } = "EUR";
        public decimal Taux { get; set; }
        public DateTime DateHeure { get; set; }
        public decimal Volume24h { get; set; }
        public decimal Variation24h { get; set; }
    }
}
