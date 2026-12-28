
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Kalenteri.App.ViewModels;

namespace Kalenteri.App.Views;

public partial class NormalCalendarView : UserControl
{
    private bool _isSynchronizingPoolScroll;
    private bool _isSynchronizingVerticalScroll;

    private CalendarViewModel? _calendarViewModel;

    public NormalCalendarView()
    {
        InitializeComponent();
        DataContextChanged += NormalCalendarView_DataContextChanged;
    }

    private void ReservationCard_Loaded(object sender, RoutedEventArgs e)
    {
        if (sender is Border card)
        {
            UpdateReservationCardToolTip(card);
        }
    }

    private void ReservationCard_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is Border card)
        {
            UpdateReservationCardToolTip(card);
        }
    }


    private static void UpdateReservationCardToolTip(Border card)
    {
        if (card.Child is not Grid grid)
        {
            return;
        }

        var stackPanel = grid.Children
            .OfType<StackPanel>()
            .FirstOrDefault();

        if (stackPanel == null)
        {
            return;
        }

        var textBlocks = stackPanel.Children
            .OfType<TextBlock>()
            .ToList();

        if (textBlocks.Count == 0)
        {
            return;
        }

        double availableWidth =
            card.ActualWidth
            - card.BorderThickness.Left
            - card.BorderThickness.Right
            - card.Padding.Left
            - card.Padding.Right
            - stackPanel.Margin.Left
            - stackPanel.Margin.Right;

        double availableHeight =
            card.ActualHeight
            - card.BorderThickness.Top
            - card.BorderThickness.Bottom
            - card.Padding.Top
            - card.Padding.Bottom
            - stackPanel.Margin.Top
            - stackPanel.Margin.Bottom;

        if (availableWidth <= 0 || availableHeight <= 0)
        {
            ToolTipService.SetIsEnabled(card, true);
            return;
        }

        double requiredHeight = 0;

        foreach (TextBlock textBlock in textBlocks)
        {
            textBlock.Measure(new Size(availableWidth, double.PositiveInfinity));

            requiredHeight += textBlock.DesiredSize.Height;
        }

        bool hasHiddenContent = requiredHeight > availableHeight + 0.5;

        ToolTipService.SetIsEnabled(card, hasHiddenContent);
    }


    private void PoolScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (_isSynchronizingPoolScroll ||
            sender is not ScrollViewer source)
        {
            return;
        }

        _isSynchronizingPoolScroll = true;

        try
        {
            foreach (ScrollViewer scrollViewer
                in FindVisualChildren<ScrollViewer>(this))
            {
                if (ReferenceEquals(scrollViewer, source))
                {
                    continue;
                }

                if (Equals(scrollViewer.Tag, "PoolHeader") || Equals(scrollViewer.Tag, "PoolTimeline"))
                {
                    scrollViewer.ScrollToHorizontalOffset(source.HorizontalOffset);
                }
            }
        }
        finally
        {
            _isSynchronizingPoolScroll = false;
        }
    }

    private void WeekVerticalScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (_isSynchronizingVerticalScroll || sender is not ScrollViewer scrollViewer)
        {
            return;
        }

        _isSynchronizingVerticalScroll = true;

        try
        {
            WeekVerticalScrollBar.Minimum = 0;
            WeekVerticalScrollBar.Maximum = scrollViewer.ScrollableHeight;
            WeekVerticalScrollBar.ViewportSize = scrollViewer.ViewportHeight;
            WeekVerticalScrollBar.LargeChange = scrollViewer.ViewportHeight;
            WeekVerticalScrollBar.SmallChange = 60;
            WeekVerticalScrollBar.Value = scrollViewer.VerticalOffset;
            WeekVerticalScrollBar.IsEnabled = scrollViewer.ScrollableHeight > 0;
        }
        finally
        {
            _isSynchronizingVerticalScroll = false;
        }
    }

    private void WeekVerticalScrollViewer_PreviewMouseWheel(object sender, System.Windows.Input.MouseWheelEventArgs e)
    {
        WeekVerticalScrollViewer.ScrollToVerticalOffset(WeekVerticalScrollViewer.VerticalOffset - e.Delta);

        e.Handled = true;
    }

    private void WeekVerticalScrollBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_isSynchronizingVerticalScroll)
        {
            return;
        }

        _isSynchronizingVerticalScroll = true;

        try
        {
            WeekVerticalScrollViewer.ScrollToVerticalOffset(e.NewValue);
        }
        finally
        {
            _isSynchronizingVerticalScroll = false;
        }
    }

    private void WeekHorizontalScrollViewer_Loaded(object sender, RoutedEventArgs e)
    {
        Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new Action(ScrollToSelectedDate));
    }

    private void NormalCalendarView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_calendarViewModel != null)
        {
            _calendarViewModel.PropertyChanged -= CalendarViewModel_PropertyChanged;
        }

        _calendarViewModel = e.NewValue as CalendarViewModel;

        if (_calendarViewModel != null)
        {
            _calendarViewModel.PropertyChanged += CalendarViewModel_PropertyChanged;
        }
    }

    private void CalendarViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CalendarViewModel.SelectedDate) ||
            e.PropertyName == nameof(CalendarViewModel.ShowCalendar))
        {
            if (DataContext is CalendarViewModel viewModel && viewModel.ShowCalendar)
            {
                Dispatcher.BeginInvoke(
                    DispatcherPriority.ContextIdle,
                    new Action(ScrollToSelectedDate));
            }
        }
    }

    private void ScrollToSelectedDate()
    {
        if (DataContext is not CalendarViewModel viewModel)
        {
            return;
        }

        // Maanantai = 0 ... sunnuntai = 6.
        int selectedDayIndex = ((int)viewModel.SelectedDate.DayOfWeek + 6) % 7;

        if (DayHeadersItemsControl.ItemContainerGenerator
            .ContainerFromIndex(selectedDayIndex)
            is not FrameworkElement dayContainer)
        {
            return;
        }

        // Haetaan valitun päivän sijainti vaakavierityksen sisällä.
        var position = dayContainer
            .TransformToAncestor(WeekHorizontalScrollViewer)
            .Transform(new Point(0, 0));

        // Siirretään valittu päivä vasempaan reunaan.
        WeekHorizontalScrollViewer.ScrollToHorizontalOffset(WeekHorizontalScrollViewer.HorizontalOffset + position.X);
    }

    private static IEnumerable<T> FindVisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        int childCount = VisualTreeHelper.GetChildrenCount(parent);

        for (int i = 0; i < childCount; i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(parent, i);

            if (child is T result)
            {
                yield return result;
            }

            foreach (T descendant in FindVisualChildren<T>(child))
            {
                yield return descendant;
            }
        }
    }
}
