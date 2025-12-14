using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Figures
{
    // Driver de dessin pour affichage console (debug/test)
    public class SupportConsoleTexte : ISupportDessin
    {
        /// Affiche la couleur sélectionnée dans la console
        public int Couleur_Selectionne(byte ARouge, byte AVert, byte ABleu)
        {
            Console.WriteLine($"[Console] Couleur sélectionnée : RGB({ARouge}, {AVert}, {ABleu})");
            return 0;
        }

        /// Affiche le tracé d'une ligne dans la console
        public int Ligne_Trace(int AX_Debut, int AY_Debut, int AX_Fin, int AY_Fin)
        {
            Console.WriteLine($"[Console] Ligne tracée de ({AX_Debut}, {AY_Debut}) à ({AX_Fin}, {AY_Fin})");
            return 0;
        }

        /// Affiche le tracé d'un cercle dans la console
        public int Cercle_Trace(int AX_Centre, int AY_Centre, int ARayon)
        {
            Console.WriteLine($"[Console] Cercle tracé au centre ({AX_Centre}, {AY_Centre}), rayon = {ARayon}");
            return 0;
        }
    }
}
