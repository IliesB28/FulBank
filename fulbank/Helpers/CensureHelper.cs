using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace fulbank.Helpers
{
    /// <summary>
    /// Filtre de censure pour les descriptions de transactions.
    /// Remplace les mots interdits par des astérisques.
    /// </summary>
    public static class CensureHelper
    {
        private static readonly HashSet<string> MotsInterdits = new(StringComparer.OrdinalIgnoreCase)
        {
            // Insultes courantes français
            "merde", "putain", "puta", "connard", "connasse", "enculé", "enculer",
            "salaud", "salope", "batard", "bâtard", "nique", "niquer",
            "ntm", "fdp", "tg", "pd", "pute", "bordel",
            "couille", "bite", "chier", "foutre", "branleur",
            "abruti", "débile", "crétin", "idiot", "imbécile",
            "con", "cul", "fck", "fuck", "shit", "ass",
            "bitch", "damn", "dick", "wtf", "stfu",
            // Insultes espagnol
            "mierda",
            // Termes haineux / discriminatoires
            "nazi", "terroriste", "jihad",
            "negre", "negro", "négro", "nègre",
            "nigga", "nigger", "niggers", "niggas",
            "juif", "juifs", "feuj",
            // Termes sensibles
            "mort", "morts",
        };

        /// <summary>
        /// Censure les mots interdits dans un texte en les remplaçant par des astérisques.
        /// </summary>
        public static string Censurer(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte)) return texte;

            string resultat = texte;
            foreach (var mot in MotsInterdits)
            {
                // Regex avec limites de mot pour éviter les faux positifs sur les mots courts (≤2 lettres)
                // Pour les mots longs, on cherche aussi à l'intérieur des mots
                string pattern = mot.Length <= 2
                    ? $@"\b{Regex.Escape(mot)}\b"
                    : $@"(?i){Regex.Escape(mot)}";

                resultat = Regex.Replace(resultat, pattern, match =>
                    new string('*', match.Length), RegexOptions.IgnoreCase);
            }

            return resultat;
        }

        /// <summary>
        /// Vérifie si un texte contient des mots interdits.
        /// </summary>
        public static bool ContientMotInterdit(string texte)
        {
            if (string.IsNullOrWhiteSpace(texte)) return false;

            foreach (var mot in MotsInterdits)
            {
                string pattern = mot.Length <= 2
                    ? $@"\b{Regex.Escape(mot)}\b"
                    : $@"(?i){Regex.Escape(mot)}";

                if (Regex.IsMatch(texte, pattern, RegexOptions.IgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
