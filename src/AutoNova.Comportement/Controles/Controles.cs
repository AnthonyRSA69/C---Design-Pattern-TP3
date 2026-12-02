namespace AutoNova.Comportement.Controles;

public record DemandeCommande(
    string Modele, int Quantite, decimal PrixTtc, decimal Acompte, int RemisePourcentage);

public record Verdict(bool Acceptee, string Motif)
{
    public static Verdict Accepte() => new(true, "Commande acceptée");
    public static Verdict Refus(string motif) => new(false, motif);
}

// Partie C.1 : le maillon
public abstract class Controle
{
    /// <summary>Accroche le maillon suivant et le renvoie, pour enchaîner.</summary>
    public Controle Puis(Controle suivant) => throw new NotImplementedException();

    public Verdict Verifier(DemandeCommande demande) => throw new NotImplementedException();

    /// <summary>Le motif de refus, ou null si ce contrôle laisse passer la demande.</summary>
    protected abstract string? MotifDeRefus(DemandeCommande demande);
}

// Partie C.2 : les contrôles concrets

#pragma warning disable CS9113 // retirer ces lignes quand le paramètre est utilisé
public class ControleStock(IReadOnlyDictionary<string, int> stock) : Controle
#pragma warning restore CS9113
{
    protected override string? MotifDeRefus(DemandeCommande d) =>
        throw new NotImplementedException();
}

public class ControleAcompte : Controle
{
    protected override string? MotifDeRefus(DemandeCommande d) =>
        throw new NotImplementedException();
}

public class ControleRemise : Controle
{
    protected override string? MotifDeRefus(DemandeCommande d) =>
        throw new NotImplementedException();
}

// Partie C.3 : la chaîne standard
public static class ChaineDeControles
{
    public static Controle Standard(IReadOnlyDictionary<string, int> stock) =>
        throw new NotImplementedException();
}
