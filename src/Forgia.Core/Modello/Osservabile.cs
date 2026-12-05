using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Forgia.Core.Modello;

/// <summary>Base per gli oggetti del modello: notifica le modifiche all'interfaccia (WPF).</summary>
public abstract class Osservabile : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T campo, T valore, [CallerMemberName] string? nome = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valore)) return false;
        campo = valore;
        Notifica(nome);
        return true;
    }

    protected void Notifica([CallerMemberName] string? nome = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nome));
}
