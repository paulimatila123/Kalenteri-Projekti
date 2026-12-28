using System.Windows;
using Kalenteri.App.ViewModels;

namespace Kalenteri.App;

public partial class MainWindow : Window
{
    public MainWindow(CalendarViewModel calendarViewModel)
    {
        InitializeComponent();
        DataContext = calendarViewModel;
    }
}