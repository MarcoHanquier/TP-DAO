using Figures;
using LogEvents;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;

namespace Orm
{
    // Couche ORM pour l'entité Dessin (et ses Figures)
    public class DessinRepository
    {
        // Insère un dessin et toutes ses figures en base
        public void InsertDessin(clsDessin dessin, int? albumId = null)
        {
            using var conn = DaoContext.GetOpenConnection();
            using var tran = conn.BeginTransaction();

            try
            {
                int dessinId;

                // 1) Insert du dessin
                using (var cmd = new SqlCommand(
                    @"INSERT INTO Dessin (Nom, DateCreation, Version, AlbumId)
                      OUTPUT INSERTED.Id
                      VALUES (@Nom, @DateCreation, @Version, @AlbumId)", conn, tran))
                {
                    cmd.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = dessin.Nom;
                    cmd.Parameters.Add("@DateCreation", SqlDbType.DateTime).Value = dessin.DateCreation;
                    cmd.Parameters.Add("@Version", SqlDbType.Real).Value = dessin.Version;
                    cmd.Parameters.Add("@AlbumId", SqlDbType.Int).Value =
                        (object?)albumId ?? DBNull.Value;

                    dessinId = (int)cmd.ExecuteScalar();
                }

                // 2) Insert de chaque figure du dessin
                dessin.Parcourir(f =>
                {
                    using var cmdFig = new SqlCommand(
                        @"INSERT INTO Figure (Nom, Type, X, Y, X2, Y2, Rayon, Couleur, DessinId)
                          VALUES (@Nom, @Type, @X, @Y, @X2, @Y2, @Rayon, @Couleur, @DessinId)",
                        conn, tran);

                    cmdFig.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = f.Nom;
                    cmdFig.Parameters.Add("@Type", SqlDbType.NVarChar, 50).Value = f.GetType().Name;
                    cmdFig.Parameters.Add("@X", SqlDbType.Int).Value = f.X;
                    cmdFig.Parameters.Add("@Y", SqlDbType.Int).Value = f.Y;

                    int x2 = 0, y2 = 0, rayon = 0;

                    if (f is Segment s)
                    {
                        var extField = typeof(Segment).GetField("extremite",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        var ext = (System.Drawing.Point)(extField?.GetValue(s) ?? new System.Drawing.Point());
                        x2 = ext.X;
                        y2 = ext.Y;
                    }
                    else if (f is Cercle c)
                    {
                        var rField = typeof(Cercle).GetField("rayon",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        rayon = (int)(rField?.GetValue(c) ?? 0);
                    }

                    cmdFig.Parameters.Add("@X2", SqlDbType.Int).Value = x2;
                    cmdFig.Parameters.Add("@Y2", SqlDbType.Int).Value = y2;
                    cmdFig.Parameters.Add("@Rayon", SqlDbType.Int).Value = rayon;
                    cmdFig.Parameters.Add("@Couleur", SqlDbType.NVarChar, 30).Value = f.Couleur.Name;
                    cmdFig.Parameters.Add("@DessinId", SqlDbType.Int).Value = dessinId;

                    cmdFig.ExecuteNonQuery();
                });

                tran.Commit();
                LogManager.Instance.Push("DessinRepository",
                    $"Dessin '{dessin.Nom}' inséré en base (Id={dessinId})");
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { /* ignore */ }

                LogManager.Instance.Push("DessinRepository",
                    $"Erreur InsertDessin : {ex.Message}", LogLevel.Error);
                throw;
            }
        }

        // Retourne simplement la liste des dessins (sans figures) pour commencer
        public List<clsDessin> GetDessins()
        {
            var result = new List<clsDessin>();

            using var conn = DaoContext.GetOpenConnection();
            using var cmd = new SqlCommand(
                @"SELECT Id, Nom, DateCreation, Version FROM Dessin",
                conn);

            try
            {
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    var d = new clsDessin(rd.GetString(1))
                    {
                        Version = (float)rd.GetDouble(3)
                    };
                    result.Add(d);
                }

                LogManager.Instance.Push("DessinRepository",
                    $"GetDessins() : {result.Count} dessin(s) récupéré(s)");
            }
            catch (Exception ex)
            {
                LogManager.Instance.Push("DessinRepository",
                    $"Erreur GetDessins : {ex.Message}", LogLevel.Error);
                throw;
            }

            return result;
        }

        // Charge un dessin complet (propriétés + figures) à partir de son Id
        public clsDessin GetDessinComplet(int dessinId)
        {
            using var conn = DaoContext.GetOpenConnection();

            try
            {
                clsDessin? dessin = null;

                // 1) Lecture des infos du dessin
                using (var cmdD = new SqlCommand(
                    @"SELECT Nom, DateCreation, Version 
                      FROM Dessin WHERE Id = @Id", conn))
                {
                    cmdD.Parameters.Add("@Id", SqlDbType.Int).Value = dessinId;

                    using var rd = cmdD.ExecuteReader();
                    if (!rd.Read())
                    {
                        throw new InvalidOperationException($"Aucun dessin Id={dessinId}");
                    }

                    var nom = rd.GetString(0);
                    var date = rd.GetDateTime(1);
                    var version = (float)rd.GetDouble(2);

                    dessin = new clsDessin(nom)
                    {
                        Version = version
                    };
                }

                // 2) Lecture des figures associées
                using (var cmdF = new SqlCommand(
                    @"SELECT Nom, Type, X, Y, X2, Y2, Rayon, Couleur
                      FROM Figure
                      WHERE DessinId = @Id
                      ORDER BY Id", conn))
                {
                    cmdF.Parameters.Add("@Id", SqlDbType.Int).Value = dessinId;

                    using var rdFig = cmdF.ExecuteReader();
                    while (rdFig.Read())
                    {
                        var nomFig = rdFig.GetString(0);
                        var type = rdFig.GetString(1);
                        int x = rdFig.GetInt32(2);
                        int y = rdFig.GetInt32(3);

                        int x2 = rdFig.IsDBNull(4) ? 0 : rdFig.GetInt32(4);
                        int y2 = rdFig.IsDBNull(5) ? 0 : rdFig.GetInt32(5);
                        int rayon = rdFig.IsDBNull(6) ? 0 : rdFig.GetInt32(6);
                        string couleurName = rdFig.GetString(7);

                        var couleur = Color.FromName(couleurName);

                        clsFigure fig =
                            type == "Segment"
                                ? new Segment(nomFig, x, y, x2, y2, couleur)
                                : type == "Cercle"
                                    ? new Cercle(nomFig, x, y, rayon, couleur)
                                    : new Segment(nomFig, x, y, x + 10, y + 10, couleur);

                        dessin!.AjouterFigure(fig);
                    }
                }

                LogManager.Instance.Push("DessinRepository",
                    $"GetDessinComplet(Id={dessinId}) : {dessin?.Nom}");

                return dessin!;
            }
            catch (Exception ex)
            {
                LogManager.Instance.Push("DessinRepository",
                    $"Erreur GetDessinComplet : {ex.Message}", LogLevel.Error);
                throw;
            }
        }
    }
}
