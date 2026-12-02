namespace AutoNova.Comportement.Suivi;

public enum Statut { EnPreparation, Expediee, Livree, Annulee }

/// <summary>L'observateur : ce qui veut être prévenu d'un changement de statut.</summary>
public interface IObservateurCommande
{
    void StatutModifie(Commande commande, Statut ancien, Statut nouveau);
}

public record StatutModifieArgs(Statut Ancien, Statut Nouveau);

// Partie A.1 : le sujet
public class Commande(string numero, string emailClient)
{
    public string Numero => numero;
    public string EmailClient => emailClient;
    public Statut Statut { get; private set; } = Statut.EnPreparation;

    private readonly List<IObservateurCommande> _observateur = [];
    // Partie A.3
    public event EventHandler<StatutModifieArgs>? StatutModifie;

    public void Abonner(IObservateurCommande observateur)
    {
        if (!_observateur.Contains(observateur)) 
        {
            _observateur.Add(observateur);
        }
    }

    public void Desabonner(IObservateurCommande observateur) => _observateur.Remove(observateur);

    public void ChangerStatut(Statut nouveau)
    {
        if (nouveau == Statut) return;
        var ancien = Statut;
        var args = new StatutModifieArgs(Statut, nouveau);
        Statut = nouveau;

        foreach (var o in _observateur.ToList())
        o.StatutModifie(this, ancien, nouveau);

        StatutModifie?.Invoke(this,args);
    }
}
