using System.Collections.Generic;

namespace AutoNova.Comportement.Suivi;

// Partie A.2 : les observateurs concrets

public class AvisClient(IMessagerie messagerie) : IObservateurCommande
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        if (ancien != nouveau)
        {
            if (nouveau != Statut.EnPreparation)
            {
                var etat = new Dictionary<Statut, string>
                {
                    [Statut.Expediee] = "expédiée",
                    [Statut.Livree] = "livrée",
                    [Statut.Annulee] = "annulée"
                };
                string message = $"Votre commande {commande.Numero} est {etat[nouveau]}";
                messagerie.Envoyer(commande.EmailClient, message);
            }
        }
        
    }
}

public class JournalDeSuivi : IObservateurCommande
{
    public List<string> Lignes { get; } = [];

    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        Lignes.Add($"{commande.Numero} : {ancien} -> {nouveau}");
    }
}

public class EnqueteSatisfaction(IMessagerie messagerie) : IObservateurCommande
{
    public void StatutModifie(Commande commande, Statut ancien, Statut nouveau)
    {
        if (nouveau == Statut.Livree) return;
        string message = $"Donnez votre avis sur la commande {commande.Numero}";
        messagerie.Envoyer(commande.EmailClient, message);
        commande.Desabonner(this);
    }
}
