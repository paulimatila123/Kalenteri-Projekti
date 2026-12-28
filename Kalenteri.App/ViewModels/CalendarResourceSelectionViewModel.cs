
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarResourceSelectionViewModel : INotifyPropertyChanged
{
    private bool _isSelected = true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public string ResourceId { get; }

    public string ResourceName { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
                return;

            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public CalendarResourceSelectionViewModel(PoolResource resource)
    {
        ResourceId = resource.Id;
        ResourceName = resource.Name;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
