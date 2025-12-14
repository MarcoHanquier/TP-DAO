using Figures;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Stage2.WpfApp
{
    // Implémentation WPF de ISupportDessin : dessine sur un Canvas
    public class SupportWpf : ISupportDessin
    {
        private readonly Canvas _canvas;
        private Color _currentColor = Colors.Black;

        public SupportWpf(Canvas canvas)
        {
            _canvas = canvas;
            _canvas.Background = new SolidColorBrush(Colors.White);
        }

        public int Couleur_Selectionne(byte ARouge, byte AVert, byte ABleu)
        {
            _currentColor = Color.FromRgb(ARouge, AVert, ABleu);
            return 0;
        }

        public int Ligne_Trace(int AX_Debut, int AY_Debut, int AX_Fin, int AY_Fin)
        {
            var line = new Line
            {
                X1 = AX_Debut,
                Y1 = AY_Debut,
                X2 = AX_Fin,
                Y2 = AY_Fin,
                Stroke = new SolidColorBrush(_currentColor),
                StrokeThickness = 2
            };
            _canvas.Children.Add(line);
            return 0;
        }

        public int Cercle_Trace(int AX_Centre, int AY_Centre, int ARayon)
        {
            var ellipse = new Ellipse
            {
                Width = ARayon * 2,
                Height = ARayon * 2,
                Stroke = new SolidColorBrush(_currentColor),
                StrokeThickness = 2
            };
            Canvas.SetLeft(ellipse, AX_Centre - ARayon);
            Canvas.SetTop(ellipse, AY_Centre - ARayon);
            _canvas.Children.Add(ellipse);
            return 0;
        }
    }
}
