
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarHallSelectionViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string HallId { get; }

    public string HallName { get; }

    public ObservableCollection<CalendarPoolSelectionViewModel> Pools { get; }

    public ICommand ToggleSelectionCommand { get; }

    public bool? IsSelected
    {
        get
        {
            if (Pools.Count == 0)
                return false;

            int selectedCount = Pools.Count(pool => pool.IsSelected == true);
            int partiallySelectedCount = Pools.Count(pool => pool.IsSelected is null);

            if (selectedCount == Pools.Count)
                return true;

            if (selectedCount == 0 && partiallySelectedCount == 0)
                return false;

            return null;
        }
    }

    public CalendarHallSelectionViewModel(string hallId, string hallName, IEnumerable<CalendarPoolSelectionViewModel> pools)
    {
        HallId = hallId;
        HallName = hallName;

        Pools = new ObservableCollection<CalendarPoolSelectionViewModel>(pools);

        ToggleSelectionCommand = new RelayCommand(ToggleSelection);

        foreach (var pool in Pools)
            pool.PropertyChanged += Pool_PropertyChanged;
    }

    private void ToggleSelection()
    {
        bool selectAll = IsSelected != true;

        foreach (var pool in Pools)
            pool.SetSelection(selectAll);

        OnPropertyChanged(nameof(IsSelected));
    }

    private void Pool_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CalendarPoolSelectionViewModel.IsSelected))
            OnPropertyChanged(nameof(IsSelected));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
