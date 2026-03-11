using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace PbsiGraoheC_
{
    public class VisualGraph
    {
        GraphMatrice graph; ///Garph a dessiner
        int largeur; ///Largeur de l'image
        int longueur; ///Longueur de l'image
        int rayon; ///Rayon des cercle représantant les noeuds
        Point[] posNoeud; ///Positions des noeuds

        public VisualGraph(GraphMatrice graph, int largeur, int longueur, int rayon = 20)
        {
            this.graph = graph;
            this.largeur = largeur;
            this.longueur = longueur;
            this.rayon = rayon;
            this.posNoeud = CalcPosNoeud();
        }

        private Point[] CalcPosNoeud()
        {
            int nbNoeud = graph.nbNoeud;
            Point[] Pos = new Point[nbNoeud];
            int centreX = largeur / 2;
            int centreY = longueur / 2;
            int rayonCercle = Math.Min(centreX, centreY)-50; ///Rayon du cercle de placement

            for(int i = 0; i<nbNoeud;i++) 
            {
                double angle = 2*Math.PI*i/nbNoeud; ///Permet de repartir a intervale régulié les noeud sur un cercle
                int x = (int)(centreX + rayonCercle * Math.Cos(angle));     ///Le cosinus de l'angle multiplié par le rayon du cercle donne la coordoné en x du point sur le cercle
                int y =  (int)(centreY + rayonCercle * Math.Sin(angle));     ///idem
                Pos[i] = new Point(x, y);       ///On enregistre les coordoné du point 'i'
            }
            return Pos;
        }

        public void DessineGraph(string chemin = "ImageGraph")
        {
            using (Bitmap bitmap = new Bitmap(largeur, longueur))
            using (Graphics dessin = Graphics.FromImage(bitmap))
            {
                dessin.SmoothingMode = SmoothingMode.AntiAlias; ///Permet que les diagonales et les courbes soit plus lisses
                dessin.Clear(Color.White); ///Fond blanc

                Pen styloArrete = new Pen(Color.Black, 2); ///On crée les stylos pour les lignes entre les sommets
                Brush PinceauCercle = Brushes.LightBlue;   ///On crée un pinceau pour dessiner les cercles
                Font PoliceNoeud = new Font("Arial", 10);  ///On definit la police d'écriture des sommets

                for (int i = 0; i < graph.nbNoeud; ++i)          ///On dessine toutes les arretes
                {
                    for (int j = i+1; j < graph.nbNoeud; ++j)    ///On commence a i+1 pour ne pas dessienr deux fois certaines arretes
                    {
                        if (graph.graphMat[i, j] == 1)       ///On se base sur la matrice pour savoir si l'on dessine l'arrete ou non
                        {
                            dessin.DrawLine(styloArrete, posNoeud[i], posNoeud[j]);
                        }
                    }
                }

                for (int i = 0; i < graph.nbNoeud; i++) ///Dessin des noeuds
                {
                    ///On definit un rectangle autour des sommet pour les dessiner
                    ///on soustrai le rayon pour centrer les cercles
                    Rectangle rectangle = new Rectangle(posNoeud[i].X - rayon, posNoeud[i].Y - rayon, rayon * 2, rayon * 2); 

                    dessin.FillEllipse(PinceauCercle, rectangle); ///On dessine les cercles
                    dessin.DrawEllipse(styloArrete, rectangle);   ///On dessine le contour du cercle (avec le meme stylo que les arretes)

                    string etiquette = (i + 1).ToString(); ///Donne le nom de chaque sommet (on fait +1 pour que se soit plus lisible)
                    SizeF tailleEtiquette = dessin.MeasureString(etiquette, PoliceNoeud); ///calcul de la taille de l'étiquette pour la centrer
                    PointF positionEtiquette = new PointF(posNoeud[i].X - tailleEtiquette.Width/2, posNoeud[i].Y - tailleEtiquette.Height/2); ///calcul de la position (centré) de l'étiquette

                    dessin.DrawString(etiquette, PoliceNoeud, Brushes.Black, positionEtiquette); ///Dessin de l'etiquette
                }
                string cheminDossier = Path.Combine(Directory.GetCurrentDirectory(), chemin);
                string cheminComplet = Path.Combine(cheminDossier, "ImageGraph.png");             ///On trouve le chemin vers le dossier ou est enregisté l'image                
                bitmap.Save(cheminComplet, ImageFormat.Png); ///On enregistre l'image

                Process.Start(new ProcessStartInfo(cheminComplet) { UseShellExecute = true }); ///On ouvre directement l'image
            }   
        }
    }
}
