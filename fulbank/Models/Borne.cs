using System;

namespace fulbank.Models
{
    public class Borne
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Localisation { get; set; } = string.Empty;
        public string Adresse { get; set; } = string.Empty;
        public bool EstActive { get; set; }
        public DateTime DateInstallation { get; set; }
        public DateTime DerniereMaintenance { get; set; }
    }
}
