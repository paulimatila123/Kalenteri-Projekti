
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Kalenteri.App.ViewModels;
using System.ComponentModel;

namespace Kalenteri.App.Views;

public partial class FitCalendarView : UserControl
{
    private bool _isFitPanning;
    private bool _fitZoomInitialized;

    private bool _isApplyingManualFitScale;

    private bool _isUpdatingFitZoom;
    private bool _fitZoomUpdateQueued;

    private Point _lastFitPanPoint;

    private double _fitBaseScale = 1.0;
    private double _fitZoomFactor = 1.0;

    private const double FitMaximumSectionHeight = 1108.0;
    private const double FitZoomStep = 1.1;

    public FitCalendarView()
    {
        InitializeComponent();

        DataContextChanged += FitCalendarView_DataContextChanged;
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

    private void FitCalendarScrollViewer_Loaded(object sender, RoutedEventArgs e)
    {
        InitializeFitZoom();
    }

    private void FitCalendarScrollViewer_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is true)
        {
            InitializeFitZoom();
        }
    }

    private void InitializeFitZoom()
    {
        ScheduleFitZoomUpdate();
    }

    private void FitCalendarScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        ScheduleFitZoomUpdate();
    }

    private void FitCalendarContent_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_isApplyingManualFitScale)
        {
            return;
        }

        ScheduleFitZoomUpdate();
    }

    private void ScheduleFitZoomUpdate()
    {
        if (_isUpdatingFitZoom || !FitCalendarScrollViewer.IsVisible || _fitZoomUpdateQueued)
        {
            return;
        }

        _fitZoomUpdateQueued = true;

        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                _fitZoomUpdateQueued = false;

                if (!FitCalendarScrollViewer.IsVisible)
                {
                    return;
                }

                UpdateFitZoom();
            }));
    }

    private void UpdateFitZoom()
    {
        if (_isUpdatingFitZoom)
        {
            return;
        }

        _isUpdatingFitZoom = true;

        try
        {
            // Säilytetään käyttäjän aiempi zoomauskerroin.
            double previousZoomFactor = _fitZoomInitialized ? _fitZoomFactor : 1.0;

            // Mitataan kalenterin luonnollinen koko ilman skaalausta.
            FitCalendarScaleTransform.ScaleX = 1.0;
            FitCalendarScaleTransform.ScaleY = 1.0;

            FitCalendarScrollViewer.UpdateLayout();

            double contentWidth = FitCalendarContent.RenderSize.Width;
            double contentHeight = FitCalendarContent.RenderSize.Height;

            double availableWidth = FitCalendarScrollViewer.ViewportWidth;
            double availableHeight = FitCalendarScrollViewer.ViewportHeight;

            if (contentWidth <= 0 || contentHeight <= 0 || availableWidth <= 0 || availableHeight <= 0)
            {
                return;
            }

            // Lasketaan uusi automaattisen sovituksen skaalaus.
            _fitBaseScale = Math.Min(1.0, Math.Min(availableWidth / contentWidth, availableHeight / contentHeight));

            // Säilytetään suhteellinen manuaalinen zoomaus,
            // mutta ei ylitetä uutta maksimizoomausta.
            double maximumScale = GetFitMaximumScale();

            double newScale = Math.Clamp(_fitBaseScale * previousZoomFactor, _fitBaseScale, maximumScale);

            _fitZoomFactor = newScale / _fitBaseScale;

            ApplyFitScale(newScale);

            _fitZoomInitialized = true;
        }
        finally
        {
            _isUpdatingFitZoom = false;
        }
    }

    private double GetFitMaximumScale()
    {
        double availableHeight = FitCalendarScrollViewer.ViewportHeight;

        if (availableHeight <= 0)
        {
            return _fitBaseScale;
        }

        double maximumScale = availableHeight / FitMaximumSectionHeight;

        return Math.Max(_fitBaseScale, maximumScale);
    }

    private void ApplyFitScale(double scale)
    {
        FitCalendarScaleTransform.ScaleX = scale;
        FitCalendarScaleTransform.ScaleY = scale;

        FitCalendarScrollViewer.UpdateLayout();
    }

    private void FitCalendarScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!_fitZoomInitialized)
        {
            return;
        }

        double currentScale = FitCalendarScaleTransform.ScaleX;

        double maximumScale = GetFitMaximumScale();

        double zoomMultiplier = Math.Pow(FitZoomStep, e.Delta / 120.0);

        double newScale = Math.Clamp(currentScale * zoomMultiplier, _fitBaseScale, maximumScale);

        if (Math.Abs(newScale - currentScale) < 0.0001)
        {
            e.Handled = true;
            return;
        }

        // Hiiren osoittaman kohdan sijainti ennen zoomausta.
        Point mousePosition = e.GetPosition(FitCalendarScrollViewer);

        double contentX = (mousePosition.X + FitCalendarScrollViewer.HorizontalOffset) / currentScale;

        double contentY = (mousePosition.Y + FitCalendarScrollViewer.VerticalOffset) / currentScale;

        _isApplyingManualFitScale = true;

        try
        {
            ApplyFitScale(newScale);
        }
        finally
        {
            _isApplyingManualFitScale = false;
        }

        // Säilytetään sama sisältökohta hiiren osoittaman kohdan alla.
        double newHorizontalOffset = contentX * newScale - mousePosition.X;

        double newVerticalOffset = contentY * newScale - mousePosition.Y;

        FitCalendarScrollViewer.ScrollToHorizontalOffset(newHorizontalOffset);
        FitCalendarScrollViewer.ScrollToVerticalOffset(newVerticalOffset);

        _fitZoomFactor = newScale / _fitBaseScale;

        e.Handled = true;
    }

    private void FitCalendarScrollViewer_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (!_fitZoomInitialized || _fitZoomFactor <= 1.001)
        {
            return;
        }

        _isFitPanning = true;

        _lastFitPanPoint = e.GetPosition(FitCalendarScrollViewer);

        FitCalendarScrollViewer.CaptureMouse();

        FitCalendarScrollViewer.Cursor = Cursors.SizeAll;

        e.Handled = true;
    }

    private void FitCalendarScrollViewer_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (!_isFitPanning)
        {
            FitCalendarScrollViewer.Cursor = _fitZoomFactor > 1.001 ? Cursors.Hand : null;

            return;
        }

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            StopFitPanning();
            return;
        }

        Point currentPoint = e.GetPosition(FitCalendarScrollViewer);

        double deltaX = currentPoint.X - _lastFitPanPoint.X;
        double deltaY = currentPoint.Y - _lastFitPanPoint.Y;

        FitCalendarScrollViewer.ScrollToHorizontalOffset(FitCalendarScrollViewer.HorizontalOffset - deltaX);

        FitCalendarScrollViewer.ScrollToVerticalOffset(FitCalendarScrollViewer.VerticalOffset - deltaY);

        _lastFitPanPoint = currentPoint;

        e.Handled = true;
    }

    private void FitCalendarScrollViewer_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        StopFitPanning();
    }

    private void StopFitPanning()
    {
        if (!_isFitPanning)
        {
            return;
        }

        _isFitPanning = false;

        FitCalendarScrollViewer.ReleaseMouseCapture();

        FitCalendarScrollViewer.Cursor = _fitZoomFactor > 1.001 ? Cursors.Hand : null;
    }

    private void FitCalendarView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is CalendarViewModel oldViewModel)
        {
            oldViewModel.PropertyChanged -= CalendarViewModel_PropertyChanged;
        }

        if (e.NewValue is CalendarViewModel newViewModel)
        {
            newViewModel.PropertyChanged += CalendarViewModel_PropertyChanged;
        }
    }

    private void CalendarViewModel_PropertyChanged(object? sender,  PropertyChangedEventArgs e)
    {
        if (sender is CalendarViewModel viewModel &&
            viewModel.FitCalendarToView)
        {
            ScheduleFitZoomUpdate();
        }
    }
}