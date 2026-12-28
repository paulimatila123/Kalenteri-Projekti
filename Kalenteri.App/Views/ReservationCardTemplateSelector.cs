using System.Windows;
using System.Windows.Controls;
using Kalenteri.App.ViewModels;

namespace Kalenteri.App.Views;

public sealed class ReservationCardTemplateSelector : DataTemplateSelector
{
    public DataTemplate? ReservationTemplate { get; set; }
    public DataTemplate? ClosureTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        if (item is CalendarReservationViewModel reservation)
        {
            return reservation.IsClosure ? ClosureTemplate : ReservationTemplate;
        }

        return base.SelectTemplate(item, container);
    }
}