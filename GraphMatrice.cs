using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PbsiGraoheC_
{
    public class GraphMatrice
    {
        int[,] GraphMat {  get; }
        public int nbNoeud;
        public int[,] graphMat { get { return GraphMat; } }
        public GraphMatrice(string Fichier)
        {
            string Ligne;
            string[] dimension = new string[3];
            using (StreamReader sr = new StreamReader(Fichier))
            {
                while ((Ligne = sr.ReadLine()) != null)
                {
                    if (!Ligne.StartsWith("%"))
                    {
                        dimension = Ligne.Split(' ');               ///Récupération des dimensions de la matrice 
                        if (dimension.Length != 3) { Console.WriteLine("Ereure lecture dimension"); }
                        break;
                    }
                }
                this.GraphMat = new int[Convert.ToInt32(dimension[0]), Convert.ToInt32(dimension[1])]; ///Initialistaion de la matrice
                while ((Ligne = sr.ReadLine()) != null)         ///remplissage de la matrice
                {
                    string[] Ids = Ligne.Split(" ");    ///Récupération des information du fichier
                    GraphMat[Convert.ToInt32(Ids[0]) - 1, Convert.ToInt32(Ids[1]) - 1] = 1; ///On remplis la matrice selon les information du fichier
                    GraphMat[Convert.ToInt32(Ids[1]) - 1, Convert.ToInt32(Ids[0]) - 1] = 1; ///Il est dis dans la consigne que les liens vont dans les deux sens
                }
            }
            this.nbNoeud = GraphMat.GetLength(0);
        }
        public void AfficherMatrice()       ///Fonction pour afficher le graph sousforme de mattrice avec les 0 en blanc et les 1 en rouge
        {
            int lignes = GraphMat.GetLength(0);
            int colonnes = GraphMat.GetLength(1);

            for (int i = 0; i < lignes; i++)
            {
                for (int j = 0; j < colonnes; j++)
                {
                    if (GraphMat[i, j] == 1)
                        Console.ForegroundColor = ConsoleColor.Red;
                    else
                        Console.ForegroundColor = ConsoleColor.White;

                    Console.Write(GraphMat[i, j] + " ");
                }
                Console.ResetColor();
                Console.WriteLine();
            }
            Console.ResetColor();
        }
                
        public bool BFS(int sommentDepart)
        {
           Queue<int> file = new Queue<int>(); ///on utlise Queue pour son comportement FIFO (first in , first out)
           HashSet<int> visites = new HashSet<int>(); ///on utilse hashset car la recherche est rapide et qu'il évite les duplica

           List<int> ordreDePassage = new List<int>(); ///On utilise une liste pour enregistrer l'ordre de passage 
            
           file.Enqueue(sommentDepart);
           visites.Add(sommentDepart);     ///On ajoute le sommet de départ a la file et on le marque comme visité

           ///A chaque itération on retire un sommet de la file et on explore ces voisins 
           ///On s'arrete donc quand file est vide (c'est a dire quand est arrivé a la fin de notre chemin)
           while (file.Count > 0) 
           {
                int sommet = file.Dequeue(); ///On retier le sommet accessible de la file pour l'explorer
                ordreDePassage.Add(sommet+1); ///On ajoute le somment a l'ordre de passage (On ajoute 1 pour le rendre plus lisible)

                for(int i = 0;i < GraphMat.GetLength(0);i++)    ///On parcourt tous les autre sommets pour trouver les voisins 
                {
                   if (GraphMat[sommet,i] == 1 && !visites.Contains(i)) ///Si le sommet i est voisin et qu'il n'a pas deja été visité il est ajouté
                   {
                        file.Enqueue(i);        ///On l'ajoute donc a la file et au visite
                        visites.Add(i);
                   }
                }
           }
           bool connexe = false;
           if(visites.Count == GraphMat.GetLength(0) ){ connexe = true; }          ///Si le nombre de viste est égale au nombre de sommet alors le graph est connexe (propriété du BFS/DFS) 
           foreach(int sommet in visites)
           {
              Console.Write(sommet + " ");                ///Affichage des sommets visité dans l'ordre
           }
           Console.WriteLine();
           return connexe;      ///On retourne un bool pour dire si le graph est connexe ou non 
        }

        public void DFS(int sommetDepart)
        {
            HashSet<int> visites = new HashSet<int>(); ///Ensemble pour marquer les sommets visités
            List<int> ordrePassage = new List<int>(); ///Liste pour enregistrer l'ordre de passage

            DFSRecursif(sommetDepart, visites, ordrePassage); ///Appel récursif
                  
            foreach (int sommet in ordrePassage)
            {
                Console.Write(sommet + " ");                   ///Affichage des sommets visité dans l'ordre
            }
            Console.WriteLine();
        }
       
        private void DFSRecursif(int sommet, HashSet<int> visites, List<int> ordrePassage)
        {
            visites.Add(sommet); ///On ajoute le sommet que l'on visite aux visites
            ordrePassage.Add(sommet + 1); ///Ajouter le sommet (1-indexé) à l'ordre de passage

            for (int i = 0; i < GraphMat.GetLength(0); i++) ///On parcours tous les sommets pour trouvé le prochains sommet à visiter
            {
                if (GraphMat[sommet, i] == 1 && !visites.Contains(i)) ///Si le sommet 'i' est voisin de 'sommet' et qu'il na pas été visité on le visite lui et ces voisins (récursivité)
                {
                    DFSRecursif(i, visites, ordrePassage); ///Appel récursif
                }
            }
        }
        public bool RechercheCycle(int sommetDepart) ///Meme principe que le DFS mais pour chercher des cycles
        {
            HashSet<int> visites = new HashSet<int>(); ///Marquage des sommets visités
            List<int> ordrePassage = new List<int>(); ///Enregistrement de l'ordre de passage
            bool contientCycle = RechercheCycleRecursif(sommetDepart, -1, visites, ordrePassage);  ///Appel récursif          
            return contientCycle;
        }
        
        private bool RechercheCycleRecursif(int sommet, int parent, HashSet<int> visites, List<int> ordrePassage)
        {
            visites.Add(sommet);
            ordrePassage.Add(sommet + 1); ///Affichage 1-indexé

            for (int i = 0; i < GraphMat.GetLength(0); i++) ///On parcours tous les sommets
            {
                if (GraphMat[sommet, i] == 1)
                {
                    if (!visites.Contains(i))
                    {
                        if (RechercheCycleRecursif(i, sommet, visites, ordrePassage))
                        {
                            return true; ///Si toutes ces conditions sont respecté, un cycle est détecté dans la récursion
                        }
                    }
                    else if (i != parent) ///Si le sommet est visité et n'est pas le parent direct, cycle trouvé
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
