using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

using System;
using System.Collections.Generic;
using System.Drawing;
using LogEvents;


namespace Figures
{
    // Classe de base abstraite pour toutes les figures géométriques
    public abstract class clsFigure
    {
        // Compteur statique pour numérotation automatique des figures ("Figure1", "Figure2", ...)
        protected static int compteur = 1;

        // Attributs de chaque figure
        private string nom;              // nom stocké en privé
        protected Point position;
        protected Color couleur;

        // Support de dessin partagé par toutes les figures (une seule instance)
        private static ISupportDessin supportDessin;

        // Propriété d'écriture seule pour affecter le driver de dessin
        // (on ne lit jamais l'instance à l'extérieur, on fait juste l'injecter)
        public static ISupportDessin SupportDessin
        {
            set => supportDessin = value;
        }

        // Nom de la figure :
        // - get public pour lire le nom depuis l'extérieur
        // - set privé pour que seule la classe puisse modifier le nom
        public string Nom
        {
            get => nom;
            private set => nom = value;
        }

        // Coordonnée X de la position
        public int X
        {
            get => position.X;
            set => position.X = value;
        }

        // Coordonnée Y de la position
        public int Y
        {
            get => position.Y;
            set => position.Y = value;
        }

        // Couleur de la figure
        public Color Couleur
        {
            get => couleur;
            set => couleur = value;
        }

        // Constructeur de base pour toutes les figures
        /// <param name="nom">Nom de la figure (auto si null/vide/blanc)</param>
        /// <param name="x">Position X</param>
        /// <param name="y">Position Y</param>
        /// <param name="couleur">Couleur (noir par défaut)</param>
        public clsFigure(string nom = null, int x = 0, int y = 0, Color? couleur = null)
        {
            // Si aucun nom valide n'est fourni (null, vide ou blancs),
            // on génère un nom automatique "Figure1", "Figure2", ...
            if (string.IsNullOrWhiteSpace(nom))
            {
                Nom = $"Figure{compteur++}";
            }
            else
            {
                // Sinon on affecte le nom fourni via le setter privé
                Nom = nom;
            }

            position = new Point(x, y);
            this.couleur = couleur ?? Color.Black;
        }

        // Méthode abstraite pour dessiner la figure (à implémenter dans chaque sous-classe)
        // La méthode Dessine() des sous-classes doit :
        // - vérifier que supportDessin != null
        // - appeler Couleur_Selectionne(...)
        // - appeler Ligne_Trace / Cercle_Trace selon la figure
        public abstract void Dessine();

        // Applique un zoom à la figure (redéfinissable selon le type)
        public virtual void Zoom(float facteur)
        {
            Console.WriteLine($"Zoom de {facteur}x appliqué à {Nom}");
        }

        // Méthode protégée utilitaire pour les sous-classes :
        // permet d'accéder au support de dessin en interne
        protected ISupportDessin GetSupportDessin()
        {
            return supportDessin;
        }
    }

    // Classe représentant un segment (ligne droite entre deux points)
    public class Segment : clsFigure
    {
        private Point extremite;

        // Constructeur d'un segment
        public Segment(string nom = null, int x1 = 0, int y1 = 0, int x2 = 1, int y2 = 1, Color? couleur = null)
            : base(nom, x1, y1, couleur)
        {
            extremite = new Point(x2, y2);
        }

        // Dessine le segment en utilisant l'interface ISupportDessin :
        // - sélection de la couleur
        // - tracé de la ligne
        // Si aucun driver n'a été affecté, aucun tracé n'est réalisé.
        public override void Dessine()
        {
            var drv = GetSupportDessin();
            if (drv == null)
                return; // pas de driver => pas de tracé

            drv.Couleur_Selectionne(couleur.R, couleur.G, couleur.B);
            drv.Ligne_Trace(X, Y, extremite.X, extremite.Y);
        }
    }

    // Classe représentant un cercle
    public class Cercle : clsFigure
    {
        private int rayon;

        // Constructeur d'un cercle
        public Cercle(string nom = null, int x = 0, int y = 0, int rayon = 1, Color? couleur = null)
            : base(nom, x, y, couleur)
        {
            this.rayon = rayon;
        }

        // Dessine le cercle en utilisant l'interface ISupportDessin :
        // - sélection de la couleur
        // - tracé du cercle
        public override void Dessine()
        {
            var drv = GetSupportDessin();
            if (drv == null)
                return;

            drv.Couleur_Selectionne(couleur.R, couleur.G, couleur.B);
            drv.Cercle_Trace(X, Y, rayon);
        }

        // Applique un zoom au rayon du cercle
        public override void Zoom(float facteur)
        {
            rayon = (int)(rayon * facteur);
            Console.WriteLine($"Cercle {Nom} : nouveau rayon = {rayon}");
        }
    }

    // Classe représentant une collection de figures (un dessin)
    public class clsDessin
    {
        private readonly List<clsFigure> figures = new List<clsFigure>();

        // Nom du dessin
        public string Nom { get; }

        // Date de création du dessin
        public DateTime DateCreation { get; } = DateTime.Now;

        // Version du dessin
        public float Version { get; set; } = 1.0f;

        // Constructeur du dessin
        public clsDessin(string nom)
        {
            Nom = nom;
        }

        // Ajoute une figure au dessin
        public void AjouterFigure(clsFigure f)
        {
            if (f != null)
                figures.Add(f);
        }

        // Supprime toutes les figures du dessin
        public void SupprimerToutes()
        {
            figures.Clear();
            Console.WriteLine("Toutes les figures ont été supprimées.");
        }

        // Dessine toutes les figures du dessin
        public void DessinerTout()
        {
            LogManager.Instance.Push("clsDessin", $"DessinerTout() sur '{Nom}' ({figures.Count} figures)");

            foreach (var f in figures)
            {
                try
                {
                    f.Dessine();
                }
                catch (Exception ex)
                {
                    LogManager.Instance.Push("clsDessin", $"Erreur Dessine() pour {f.Nom} : {ex.Message}", LogLevel.Error);
                }
            }
        }

        // Recherche une figure par son nom exact
        public clsFigure FigureParNom(string nom)
        {
            return figures.Find(f => f.Nom == nom);
        }

        // Parcourt toutes les figures avec une action personnalisée (delegate)
        public void Parcourir(Action<clsFigure> action)
        {
            foreach (var f in figures)
            {
                action(f);
            }
        }

        // Sauvegarde le dessin courant dans un fichier JSON (phase d'analyse)
        public void SauverEnJson(string cheminFichier)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var dto = new DessinDto(this);
            string json = JsonSerializer.Serialize(dto, options);
            File.WriteAllText(cheminFichier, json);
        }

        // Charge un dessin à partir d'un fichier JSON
        public static clsDessin ChargerDepuisJson(string cheminFichier)
        {
            string json = File.ReadAllText(cheminFichier);

            var options = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() }
            };

            var dto = JsonSerializer.Deserialize<DessinDto>(json, options)
                      ?? throw new InvalidOperationException("JSON invalide");

            return dto.ToDessin();
        }

    }

    // Objet de transfert pour sérialiser un dessin
    internal class DessinDto
    {
        public string Nom { get; set; } = "";
        public DateTime DateCreation { get; set; }
        public float Version { get; set; }
        public List<FigureDto> Figures { get; set; } = new();

        public DessinDto() { }

        public DessinDto(clsDessin dessin)
        {
            Nom = dessin.Nom;
            DateCreation = dessin.DateCreation;
            Version = dessin.Version;

            dessin.Parcourir(f => Figures.Add(new FigureDto(f)));
        }

        public clsDessin ToDessin()
        {
            var d = new clsDessin(Nom) { Version = Version };

            foreach (var f in Figures)
                d.AjouterFigure(f.ToFigure());

            return d;
        }
    }

    // Objet de transfert pour une figure (Segment ou Cercle)
    internal class FigureDto
    {
        public string Type { get; set; } = "";          // "Segment" ou "Cercle"
        public string Nom { get; set; } = "";
        public int X { get; set; }
        public int Y { get; set; }
        public int X2 { get; set; }                     // pour Segment
        public int Y2 { get; set; }
        public int Rayon { get; set; }                  // pour Cercle
        public string Couleur { get; set; } = "Black";

        public FigureDto() { }

        public FigureDto(clsFigure f)
        {
            Type = f.GetType().Name;
            Nom = f.Nom;
            X = f.X;
            Y = f.Y;
            Couleur = f.Couleur.Name;

            if (f is Segment s)
            {
                // Récupération de l'extrémité via réflexion (champ privé "extremite")
                var extField = typeof(Segment).GetField("extremite",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var ext = (System.Drawing.Point)(extField?.GetValue(s) ?? new System.Drawing.Point());
                X2 = ext.X;
                Y2 = ext.Y;
            }
            else if (f is Cercle c)
            {
                var rayonField = typeof(Cercle).GetField("rayon",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                Rayon = (int)(rayonField?.GetValue(c) ?? 0);
            }
        }

        public clsFigure ToFigure()
        {
            var color = Color.FromName(Couleur);

            return Type switch
            {
                "Segment" => new Segment(Nom, X, Y, X2, Y2, color),
                "Cercle" => new Cercle(Nom, X, Y, Rayon, color),
                _ => new Segment(Nom, X, Y, X + 10, Y + 10, color)
            };
        }
    }

}