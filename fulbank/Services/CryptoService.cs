using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using fulbank.Models;

namespace fulbank.Services
{
    public class CryptoService
    {
        // Obtenir les cours actuels
        public static Dictionary<string, decimal> GetCoursActuels()
        {
            // Priorité : API CoinGecko (temps réel)
            try
            {
                var task = Task.Run(() => CoinGeckoService.GetCurrentPricesAsync());
                if (task.Wait(TimeSpan.FromSeconds(5)))
                {
                    var livePrices = task.Result;
                    if (livePrices != null && livePrices.Count > 0)
                        return livePrices;
                }
            }
            catch { }

            // Fallback : BDD si l'API est inaccessible
            var cours = DataService.GetCoursDepuisBDD();
            var result = new Dictionary<string, decimal>();
            foreach (var c in cours)
            {
                result[c.Cryptomonnaie] = c.Taux;
            }
            if (result.Count > 0)
                return result;

            // Valeurs par défaut en dernier recours
            return new Dictionary<string, decimal>
            {
                { "BTC", 50000m }, { "ETH", 2500m },
                { "USDT", 0.92m }, { "BNB", 350m }
            };
        }

        // Acheter de la cryptomonnaie
        public static (bool success, string message) AcheterCrypto(
            int utilisateurId,
            int compteSourceId,
            string crypto,
            decimal montantEUR)
        {
            if (montantEUR <= 0)
            {
                return (false, "Le montant doit être supérieur à zéro.");
            }

            var compte = DataService.GetCompteById(compteSourceId);
            if (compte == null || compte.UtilisateurId != utilisateurId)
            {
                return (false, "Compte introuvable.");
            }

            if (compte.Solde < montantEUR)
            {
                return (false, "Solde insuffisant.");
            }

            var coursActuel = DataService.GetCoursCrypto(crypto);
            if (coursActuel == null)
            {
                return (false, "Cryptomonnaie non supportée.");
            }

            decimal quantiteCrypto = montantEUR / coursActuel.Taux;
            
            var portefeuille = DataService.GetPortefeuilleUtilisateur(utilisateurId);
            if (portefeuille == null)
            {
                return (false, "Portefeuille crypto introuvable.");
            }

            // Déduire du compte bancaire
            compte.Solde -= montantEUR;
            DataService.MettreAJourSoldeCompte(compte.Id, compte.Solde);

            // Ajouter au portefeuille crypto
            switch (crypto)
            {
                case "BTC":
                    portefeuille.SoldeBTC += quantiteCrypto;
                    break;
                case "ETH":
                    portefeuille.SoldeETH += quantiteCrypto;
                    break;
                case "USDT":
                    portefeuille.SoldeUSDT += quantiteCrypto;
                    break;
                case "BNB":
                    portefeuille.SoldeBNB += quantiteCrypto;
                    break;
                default:
                    return (false, "Cryptomonnaie non supportée.");
            }

            portefeuille.DerniereMiseAJour = DateTime.Now;
            DataService.MettreAJourPortefeuille(portefeuille);

            // Enregistrer la transaction
            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.AchatCrypto,
                Montant = montantEUR,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = $"Achat de {quantiteCrypto:F8} {crypto}",
                CompteSource = compte.IBAN,
                CryptomonnaieDestination = crypto,
                TauxChange = coursActuel.Taux,
                UtilisateurId = utilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, $"Achat de {quantiteCrypto:F8} {crypto} effectué avec succès.");
        }

        // Vendre de la cryptomonnaie
        public static (bool success, string message) VendreCrypto(
            int utilisateurId,
            int compteDestinationId,
            string crypto,
            decimal quantiteCrypto)
        {
            if (quantiteCrypto <= 0)
            {
                return (false, "La quantité doit être supérieure à zéro.");
            }

            var compte = DataService.GetCompteById(compteDestinationId);
            if (compte == null || compte.UtilisateurId != utilisateurId)
            {
                return (false, "Compte introuvable.");
            }

            var portefeuille = DataService.GetPortefeuilleUtilisateur(utilisateurId);
            if (portefeuille == null)
            {
                return (false, "Portefeuille crypto introuvable.");
            }

            // Vérifier le solde crypto
            decimal soldeActuel = 0;
            switch (crypto)
            {
                case "BTC":
                    soldeActuel = portefeuille.SoldeBTC;
                    break;
                case "ETH":
                    soldeActuel = portefeuille.SoldeETH;
                    break;
                case "USDT":
                    soldeActuel = portefeuille.SoldeUSDT;
                    break;
                case "BNB":
                    soldeActuel = portefeuille.SoldeBNB;
                    break;
                default:
                    return (false, "Cryptomonnaie non supportée.");
            }

            if (soldeActuel < quantiteCrypto)
            {
                return (false, "Solde crypto insuffisant.");
            }

            var coursActuel = DataService.GetCoursCrypto(crypto);
            if (coursActuel == null)
            {
                return (false, "Cryptomonnaie non supportée.");
            }

            decimal montantEUR = quantiteCrypto * coursActuel.Taux;

            // Déduire du portefeuille crypto
            switch (crypto)
            {
                case "BTC":
                    portefeuille.SoldeBTC -= quantiteCrypto;
                    break;
                case "ETH":
                    portefeuille.SoldeETH -= quantiteCrypto;
                    break;
                case "USDT":
                    portefeuille.SoldeUSDT -= quantiteCrypto;
                    break;
                case "BNB":
                    portefeuille.SoldeBNB -= quantiteCrypto;
                    break;
            }

            portefeuille.DerniereMiseAJour = DateTime.Now;
            DataService.MettreAJourPortefeuille(portefeuille);

            // Créditer le compte bancaire
            compte.Solde += montantEUR;
            DataService.MettreAJourSoldeCompte(compte.Id, compte.Solde);

            // Enregistrer la transaction
            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.VenteCrypto,
                Montant = montantEUR,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = $"Vente de {quantiteCrypto:F8} {crypto}",
                CryptomonnaieSource = crypto,
                CompteDestination = compte.IBAN,
                TauxChange = coursActuel.Taux,
                UtilisateurId = utilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, $"Vente de {quantiteCrypto:F8} {crypto} effectuée avec succès pour {montantEUR:C}.");
        }

        // Échanger entre cryptomonnaies
        public static (bool success, string message) EchangerCrypto(
            int utilisateurId,
            string cryptoSource,
            string cryptoDestination,
            decimal quantiteSource)
        {
            if (quantiteSource <= 0)
            {
                return (false, "La quantité doit être supérieure à zéro.");
            }

            var portefeuille = DataService.GetPortefeuilleUtilisateur(utilisateurId);
            if (portefeuille == null)
            {
                return (false, "Portefeuille crypto introuvable.");
            }

            // Vérifier le solde source
            decimal soldeSource = 0;
            switch (cryptoSource)
            {
                case "BTC": soldeSource = portefeuille.SoldeBTC; break;
                case "ETH": soldeSource = portefeuille.SoldeETH; break;
                case "USDT": soldeSource = portefeuille.SoldeUSDT; break;
                case "BNB": soldeSource = portefeuille.SoldeBNB; break;
                default: return (false, "Cryptomonnaie source non supportée.");
            }

            if (soldeSource < quantiteSource)
            {
                return (false, "Solde crypto source insuffisant.");
            }

            var coursSource = DataService.GetCoursCrypto(cryptoSource);
            var coursDestination = DataService.GetCoursCrypto(cryptoDestination);
            
            if (coursSource == null || coursDestination == null)
            {
                return (false, "Cours introuvables.");
            }

            // Calculer la quantité destination
            decimal valeurEUR = quantiteSource * coursSource.Taux;
            decimal quantiteDestination = valeurEUR / coursDestination.Taux;

            // Mettre à jour le portefeuille
            switch (cryptoSource)
            {
                case "BTC": portefeuille.SoldeBTC -= quantiteSource; break;
                case "ETH": portefeuille.SoldeETH -= quantiteSource; break;
                case "USDT": portefeuille.SoldeUSDT -= quantiteSource; break;
                case "BNB": portefeuille.SoldeBNB -= quantiteSource; break;
            }

            switch (cryptoDestination)
            {
                case "BTC": portefeuille.SoldeBTC += quantiteDestination; break;
                case "ETH": portefeuille.SoldeETH += quantiteDestination; break;
                case "USDT": portefeuille.SoldeUSDT += quantiteDestination; break;
                case "BNB": portefeuille.SoldeBNB += quantiteDestination; break;
            }

            portefeuille.DerniereMiseAJour = DateTime.Now;
            DataService.MettreAJourPortefeuille(portefeuille);

            // Enregistrer la transaction
            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.EchangeCrypto,
                Montant = valeurEUR,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = $"Échange {quantiteSource:F8} {cryptoSource} → {quantiteDestination:F8} {cryptoDestination}",
                CryptomonnaieSource = cryptoSource,
                CryptomonnaieDestination = cryptoDestination,
                UtilisateurId = utilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, $"Échange effectué : {quantiteDestination:F8} {cryptoDestination} reçus.");
        }
    }
}
