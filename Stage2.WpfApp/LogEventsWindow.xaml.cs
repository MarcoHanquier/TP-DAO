using System;
using System.Collections.ObjectModel;
using System.Windows;
using LogEvents;

namespace Stage2.WpfApp
{
    // Fenêtre dédiée à l'affichage des events LogEvents
    public partial class LogEventsWindow : Window
    {
        private readonly ObservableCollection<string> _logLines = new();

        public LogEventsWindow()
        {
            InitializeComponent();

            listLogs.ItemsSource = _logLines;

            // Abonnement au singleton LogManager
            LogManager.Instance.OnNewEvent += OnNewEvent;
        }

        private void OnNewEvent(LogEvent evt)
        {
            Dispatcher.Invoke(() =>
            {
                _logLines.Add(
                    $"[{evt.Timestamp:HH:mm:ss}] [{evt.Level}] {evt.Source} : {evt.Message}");
            });
        }

        private void BtnFlush_Click(object sender, RoutedEventArgs e)
        {
            LogManager.Instance.Push("LogEventsWindow", "Flush demandé depuis la fenêtre LogEvents", LogLevel.Info);
            LogManager.Instance.Flush();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            // On se désabonne pour éviter les fuites mémoire
            LogManager.Instance.OnNewEvent -= OnNewEvent;
            base.OnClosed(e);
        }
    }
}
