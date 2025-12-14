using LogEvents;
using System;
using System.Windows;
using System.Windows.Controls;
using Figures;
using Microsoft.Win32;   // pour OpenFileDialog
using Orm;



namespace Stage2.WpfApp
{
    public partial class MainWindow : Window
    {
        private readonly System.Collections.ObjectModel.ObservableCollection<string> _logLines =
            new();
        private clsDessin? _currentDessin;


        public MainWindow()
        {
            InitializeComponent();

            listLogs.ItemsSource = _logLines;

            // Abonnement aux événements de LogManager
            LogManager.Instance.OnNewEvent += evt =>
            {
                Dispatcher.Invoke(() =>
                {
                    _logLines.Add(
                        $"[{evt.Timestamp:HH:mm:ss}] [{evt.Level}] {evt.Source} : {evt.Message}");
                });
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LogManager.Instance.Push("MainWindow", "Application WPF démarrée");
            // Créer un support WPF qui implémente ISupportDessin (SupportWpf à coder)
            var support = new SupportWpf(canvasDessin);
            clsFigure.SupportDessin = support;

            LogManager.Instance.Push("MainWindow", "SupportWpf initialisé");

            // Exemple de dessin
            var dessin = new clsDessin("DessinWPF");
            dessin.AjouterFigure(new Segment("Seg1", 10, 10, 200, 50, System.Drawing.Color.Red));
            dessin.AjouterFigure(new Cercle("Cerc1", 150, 150, 40, System.Drawing.Color.Blue));

            LogManager.Instance.Push("MainWindow", $"Dessin '{dessin.Nom}' créé avec 2 figures");
            dessin.DessinerTout();

            _currentDessin = dessin;
            LogManager.Instance.Push("MainWindow", $"Dessin '{dessin.Nom}' tracé");

            //dessin.SauverEnJson("dessin_test.json");
            //LogManager.Instance.Push("MainWindow", "dessin_test.json sauvegardé pour analyse JSON");

        }

        private void BtnFlush_Click(object sender, RoutedEventArgs e)
        {
            LogManager.Instance.Push("MainWindow", "Flush demandé");
            LogManager.Instance.Flush();
        }

        private void BtnLoadJson_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Fichiers JSON (*.json)|*.json|Tous les fichiers (*.*)|*.*",
                Title = "Choisir un fichier de dessin JSON"
            };

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    canvasDessin.Children.Clear();
                    LogManager.Instance.Push("MainWindow", $"Chargement JSON depuis '{dlg.FileName}'");

                    var dessin = clsDessin.ChargerDepuisJson(dlg.FileName);
                    LogManager.Instance.Push("MainWindow",
                        $"Dessin '{dessin.Nom}' chargé depuis {dlg.FileName}");

                    dessin.DessinerTout();
                }
                catch (Exception ex)
                {
                    LogManager.Instance.Push("MainWindow",
                        $"Erreur chargement JSON : {ex.Message}", LogLevel.Error);
                    MessageBox.Show($"Erreur : {ex.Message}");
                }
            }
        }

        private void BtnShowLogs_Click(object sender, RoutedEventArgs e)
        {
            var win = new LogEventsWindow
            {
                Owner = this
            };
            win.Show();
        }

        private void BtnSaveDb_Click(object sender, RoutedEventArgs e)
        {
            if (_currentDessin == null)
            {
                MessageBox.Show("Aucun dessin courant à sauvegarder.");
                return;
            }

            try
            {
                var repo = new DessinRepository();
                repo.InsertDessin(_currentDessin);

                MessageBox.Show("Dessin sauvegardé en base.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur sauvegarde base : {ex.Message}");
            }
        }



    }
}
