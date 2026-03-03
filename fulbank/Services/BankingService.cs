using System;
using System.Collections.Generic;
using fulbank.Models;

namespace fulbank.Services
{
    public class BankingService
    {
        // Effectuer un virement
        public static (bool success, string message) EffectuerVirement(
            int compteSourceId,
            string ibanDestination,
            decimal montant,
            string description)
        {
            if (montant <= 0)
            {
                return (false, "Le montant doit être supérieur à zéro.");
            }

            var compteSource = DataService.GetCompteById(compteSourceId);
            if (compteSource == null)
            {
                return (false, "Compte source introuvable.");
            }

            if (compteSource.Solde < montant)
            {
                return (false, "Solde insuffisant.");
            }

            // Déduire du compte source
            compteSource.Solde -= montant;
            DataService.MettreAJourSoldeCompte(compteSource.Id, compteSource.Solde);

            // Si le compte destination existe dans la banque, le créditer
            var compteDestination = DataService.GetCompteByIBAN(ibanDestination);
            
            if (compteDestination != null)
            {
                compteDestination.Solde += montant;
                DataService.MettreAJourSoldeCompte(compteDestination.Id, compteDestination.Solde);
            }

            // Enregistrer la transaction
            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.Virement,
                Montant = montant,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = description,
                CompteSource = compteSource.IBAN,
                CompteDestination = ibanDestination,
                UtilisateurId = compteSource.UtilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, "Virement effectué avec succès.");
        }

        // Effectuer un dépôt
        public static (bool success, string message) EffectuerDepot(int compteId, decimal montant)
        {
            if (montant <= 0)
            {
                return (false, "Le montant doit être supérieur à zéro.");
            }

            var compte = DataService.GetCompteById(compteId);
            if (compte == null)
            {
                return (false, "Compte introuvable.");
            }

            compte.Solde += montant;
            DataService.MettreAJourSoldeCompte(compte.Id, compte.Solde);

            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.Depot,
                Montant = montant,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = "Dépôt en espèces",
                CompteDestination = compte.IBAN,
                UtilisateurId = compte.UtilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, $"Dépôt de {montant:C} effectué avec succès.");
        }

        // Effectuer un retrait
        public static (bool success, string message) EffectuerRetrait(int compteId, decimal montant)
        {
            if (montant <= 0)
            {
                return (false, "Le montant doit être supérieur à zéro.");
            }

            var compte = DataService.GetCompteById(compteId);
            if (compte == null)
            {
                return (false, "Compte introuvable.");
            }

            if (compte.Solde < montant)
            {
                return (false, "Solde insuffisant.");
            }

            compte.Solde -= montant;
            DataService.MettreAJourSoldeCompte(compte.Id, compte.Solde);

            var transaction = new Transaction
            {
                Id = DataService.GetNextTransactionId(),
                Type = TypeTransaction.Retrait,
                Montant = montant,
                Devise = "EUR",
                DateTransaction = DateTime.Now,
                Statut = StatutTransaction.Validee,
                Description = "Retrait en espèces",
                CompteSource = compte.IBAN,
                UtilisateurId = compte.UtilisateurId,
                BorneId = DataService.GetBorneActive()?.Id
            };
            DataService.AjouterTransaction(transaction);

            return (true, $"Retrait de {montant:C} effectué avec succès.");
        }

        // Obtenir l'historique des transactions
        public static List<Transaction> GetHistorique(int utilisateurId)
        {
            return DataService.GetTransactionsUtilisateur(utilisateurId);
        }
    }
}
