using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace TransGest.App.ViewModels;

/// <summary>Base de tous les ViewModels : prévient l'écran quand une propriété change (INotifyPropertyChanged).</summary>
public abstract class ViewModelBase : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? nom = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nom));

    protected bool Changer<T>(ref T champ, T valeur, [CallerMemberName] string? nom = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur)) return false;
        champ = valeur;
        OnPropertyChanged(nom);
        return true;
    }
}

/// <summary>Une commande de bouton : ce qu'il faut faire, et quand c'est permis (bouton grisé sinon).</summary>
public class Commande : ICommand
{
    private readonly Action<object?> _executer;
    private readonly Func<object?, bool>? _peutExecuter;

    public Commande(Action<object?> executer, Func<object?, bool>? peutExecuter = null)
    {
        _executer = executer;
        _peutExecuter = peutExecuter;
    }

    public Commande(Action executer, Func<bool>? peutExecuter = null)
        : this(_ => executer(), peutExecuter == null ? null : _ => peutExecuter()) { }

    public bool CanExecute(object? parametre) => _peutExecuter?.Invoke(parametre) ?? true;
    public void Execute(object? parametre) => _executer(parametre);

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }
}
