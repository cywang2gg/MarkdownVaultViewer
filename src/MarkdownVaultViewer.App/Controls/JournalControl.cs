using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System;
using System.Globalization;
using Calendar = System.Windows.Controls.Calendar;

namespace MarkdownVaultViewer.App.Controls;

public class JournalControl : UserControl
{
    private readonly Calendar _calendar;
    private readonly TextBox _journalContent;
    
    public JournalControl()
    {
        var grid = new Grid();
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        
        // Calendar
        _calendar = new Calendar
        {
            SelectedDate = DateTime.Today,
            Background = Brushes.White,
            BorderThickness = new Thickness(0)
        };
        _calendar.SelectedDatesChanged += Calendar_SelectedDatesChanged;
        grid.Children.Add(_calendar);
        Grid.SetRow(_calendar, 0);
        
        // Journal Content
        _journalContent = new TextBox
        {
            AcceptsReturn = true,
            AcceptsTab = true,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 14,
            Background = Brushes.White,
            BorderThickness = new Thickness(0)
        };
        grid.Children.Add(_journalContent);
        Grid.SetRow(_journalContent, 1);
        
        Content = grid;
    }
    
    private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_calendar.SelectedDate.HasValue)
        {
            LoadJournal(_calendar.SelectedDate.Value);
        }
    }
    
    public void LoadJournal(DateTime date)
    {
        // Logseq journal format: 2026_06_28.md
        var journalFileName = date.ToString("yyyy_MM_dd", CultureInfo.InvariantCulture);
        
        // TODO: Load journal file
        _journalContent.Text = $"Journal for {journalFileName}\n\n";
    }
    
    public string GetJournalFileName(DateTime date)
    {
        return date.ToString("yyyy_MM_dd", CultureInfo.InvariantCulture) + ".md";
    }
    
    public DateTime? GetSelectedDate()
    {
        return _calendar.SelectedDate;
    }
}