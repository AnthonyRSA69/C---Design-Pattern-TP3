namespace AutoNova.Comportement.Configurateur;

// Partie B.2 : l'invocateur
public class Historique
{
    public bool PeutAnnuler => throw new NotImplementedException();
    public bool PeutRetablir => throw new NotImplementedException();

    /// <summary>Libellés des commandes faites, de la plus ancienne à la plus récente.</summary>
    public IEnumerable<string> Libelles => throw new NotImplementedException();

    public void Executer(ICommande commande) => throw new NotImplementedException();

    /// <summary>Annule la dernière commande faite ; false s'il n'y en a aucune.</summary>
    public bool Annuler() => throw new NotImplementedException();

    /// <summary>Rejoue la dernière commande annulée ; false s'il n'y en a aucune.</summary>
    public bool Retablir() => throw new NotImplementedException();
}
