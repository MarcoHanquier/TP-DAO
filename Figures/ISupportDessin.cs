using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Figures
{
    // Interface définissant les méthodes pour tous les drivers de dessin
    public interface ISupportDessin
    {
        // Sélectionne une couleur pour les prochains tracés
        int Couleur_Selectionne(byte ARouge, byte AVert, byte ABleu);

        // Trace une ligne entre deux points
        int Ligne_Trace(int AX_Debut, int AY_Debut, int AX_Fin, int AY_Fin);

        // Trace un cercle à partir d'un centre et d'un rayon
        int Cercle_Trace(int AX_Centre, int AY_Centre, int ARayon);
    }
}

