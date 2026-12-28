
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarPoolSelectionViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool _isUpdatingSelection;

    public string PoolId { get; }
    public string SwimmingHallId { get; }
    public string SwimmingHallName { get; }
    public string PoolName { get; }

    public string DisplayName => $"{SwimmingHallName} – {PoolName}";

    public ObservableCollection<CalendarResourceSelectionViewModel> Resources { get; }

    public ICommand ToggleSelectionCommand { get; }

    public bool HasMultipleResources => Resources.Count > 1;

    public bool? IsSelected
    {
        get
        {
            if (Resources.Count == 0)
                return false;

            int selectedCount = Resources.Count(resource => resource.IsSelected);

            if (selectedCount == 0)
                return false;

            if (selectedCount == Resources.Count)
                return true;

            return null;
        }
    }

    public CalendarPoolSelectionViewModel(SwimmingPool pool, string swimmingHallName, IEnumerable<PoolResource> resources)
    {
        PoolId = pool.Id;
        SwimmingHallId = pool.SwimmingHallId;
        SwimmingHallName = swimmingHallName;
        PoolName = pool.Name;

        Resources = new ObservableCollection<CalendarResourceSelectionViewModel>(resources.Select(resource => new CalendarResourceSelectionViewModel(resource)));

        ToggleSelectionCommand = new RelayCommand(ToggleSelection);

        foreach (var resource in Resources)
        {
            resource.PropertyChanged += Resource_PropertyChanged;
        }
    }

    public void SetSelection(bool isSelected)
    {
        _isUpdatingSelection = true;

        try
        {
            foreach (var resource in Resources)
            {
                resource.IsSelected = isSelected;
            }
        }
        finally
        {
            _isUpdatingSelection = false;
        }

        OnPropertyChanged(nameof(IsSelected));
    }

    private void ToggleSelection()
    {
        SetSelection(IsSelected != true);
    }

    private void Resource_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_isUpdatingSelection)
            return;

        if (e.PropertyName == nameof(CalendarResourceSelectionViewModel.IsSelected))
        {
            OnPropertyChanged(nameof(IsSelected));
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
