using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Figures
{
    /// Driver de dessin pour imprimante Canon (simulation)
    public class SupportImprimanteCanon : ISupportDessin
    {
        /// Envoie la commande de couleur à l'imprimante
        public int Couleur_Selectionne(byte ARouge, byte AVert, byte ABleu)
        {
            Console.WriteLine($"[Imprimante Canon] Couleur configurée : RGB({ARouge}, {AVert}, {ABleu})");
            return 0;
        }

        /// Envoie la commande de tracé de ligne à l'imprimante
        public int Ligne_Trace(int AX_Debut, int AY_Debut, int AX_Fin, int AY_Fin)
        {
            Console.WriteLine($"[Imprimante Canon] Impression ligne de ({AX_Debut}, {AY_Debut}) à ({AX_Fin}, {AY_Fin})");
            return 0;
        }

        /// Envoie la commande de tracé de cercle à l'imprimante
        public int Cercle_Trace(int AX_Centre, int AY_Centre, int ARayon)
        {
            Console.WriteLine($"[Imprimante Canon] Impression cercle au centre ({AX_Centre}, {AY_Centre}), rayon = {ARayon}");
            return 0;
        }
    }
}
