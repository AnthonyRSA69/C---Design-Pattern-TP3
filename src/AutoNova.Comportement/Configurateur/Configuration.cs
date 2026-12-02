namespace AutoNova.Comportement.Configurateur;

/// <summary>Le récepteur : la configuration en cours dans le configurateur (fourni).</summary>
public class Configuration(string modele)
{
    private readonly List<string> _options = [];

    public string Modele => modele;
    public string Couleur { get; set; } = "blanc";
    public IReadOnlyList<string> Options => _options;

    public bool Contient(string option) => _options.Contains(option);
    public int PositionDe(string option) => _options.IndexOf(option);
    public void Ajouter(string option) => _options.Add(option);
    public void Inserer(int position, string option) => _options.Insert(position, option);
    public bool Retirer(string option) => _options.Remove(option);
    public void ViderOptions() => _options.Clear();

    public override string ToString() =>
        $"{Modele} {Couleur} [{string.Join(", ", _options)}]";

    // Bonus : le memento
    public IInstantane Sauvegarder() => throw new NotImplementedException();

    public void Restaurer(IInstantane sauvegarde) => throw new NotImplementedException();
}

/// <summary>Une sauvegarde opaque de la configuration (bonus).</summary>
public interface IInstantane;
