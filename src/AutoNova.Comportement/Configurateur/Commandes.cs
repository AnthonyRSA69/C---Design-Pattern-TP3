namespace AutoNova.Comportement.Configurateur;

/// <summary>La commande (fournie).</summary>
public interface ICommande
{
    string Libelle { get; }
    void Executer();
    void Annuler();
}

// Partie B.1 : les commandes concrètes

public class AjouterOption(Configuration config, string option) : ICommande
{
    public string Libelle => $"Ajouter {option}";
    public void Executer()
    {
        if (config.Contient(option))
        {
            throw new InvalidOperationException($"L'option {option} est déjà présente");
        }
        else{
            config.Ajouter(option);
        }
    }
    public void Annuler() => config.Retirer(option);
}

public class RetirerOption(Configuration config, string option) : ICommande
{
    private int index = 0;
    public string Libelle => $"Retirer {option}";
    public void Executer() 
    {
        if (config.Contient(option))
        {
            index = config.PositionDe(option);
            config.Retirer(option);
        }
        else
        {
            throw new InvalidOperationException($"L'option {option} déjà absente !");
        }
    }
    public void Annuler() => config.Inserer(index,option);
}

public class ChangerCouleur(Configuration config, string couleur) : ICommande
{
    private string _couleur = config.Couleur;
    public string Libelle => $"Couleur {couleur}";
    public void Executer() 
    {
        _couleur = config.Couleur;
        config.Couleur = couleur;
    }
    public void Annuler() => config.Couleur = _couleur;
}

// Partie B.3 : la macro-commande
#pragma warning disable CS9113
public class MacroCommande(string libelle, params ICommande[] commandes) : ICommande
{
    public string Libelle => throw new NotImplementedException();
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}

// Bonus
public class Reinitialiser(Configuration config) : ICommande
{
    public string Libelle => "Réinitialiser";
    public void Executer() => throw new NotImplementedException();
    public void Annuler() => throw new NotImplementedException();
}
#pragma warning restore CS9113
