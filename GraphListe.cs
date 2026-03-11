using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PbsiGraoheC_
{
    public class Noeud
    {
        int IdNoeud;
        public string NomNoeud;        

        public Noeud(int IdNoeud, string NomNoeud)
        {
            this.IdNoeud = IdNoeud;
            this.NomNoeud = NomNoeud;            
        }
    }
    public class Liens
    {
        Noeud N1;
        Noeud N2;
        int ponderation; /// on mets 0 pour un lien non ponderré

        public Liens(Noeud noeud1, Noeud noued2, int pondération = 0)
        {
            this.N1 = noeud1;
            this.N2 = noued2;
            this.ponderation = pondération;
        }

        public void AfficherLiens()
        {
            Console.WriteLine($"{N1.NomNoeud} ↔ {N2.NomNoeud} (Poids: {ponderation})");
        }
    }
    public class Graph
    {
        List<Noeud> noeuds;
        List<Liens> liens;

        public Graph()
        {
            this.noeuds = new List<Noeud>();
            this.liens = new List<Liens>();
        }

        public static Graph CreerGraph(string FichierMtx) 
        {
            string Ligne;
            int Id1;
            int Id2;
            Noeud N1;
            Noeud N2;
            Graph graph = new Graph();
            
            using (StreamReader sr = new StreamReader(FichierMtx))
            {
                while ((Ligne = sr.ReadLine()).StartsWith("%")) { } ///Permet de sauter les lignes de commenatires                
                //sr.ReadLine(); ///Permet de sauter la ligne de dimmension

                while ((Ligne = sr.ReadLine()) != null)
                {
                    string[] Ids = Ligne.Split(' ');

                    Id1 = Convert.ToInt32(Ids[0]);
                    Id2 = Convert.ToInt32(Ids[1]);
                    N1 = new Noeud(Id1, "Noeud" + Convert.ToString(Id1));
                    N2 = new Noeud(Id2, "Noeud" + Convert.ToString(Id2));

                    if (!graph.noeuds.Contains(N1))
                    {                        
                        graph.noeuds.Add(N1);                        
                    }

                    if (!graph.noeuds.Contains(N2))
                    {
                        graph.noeuds.Add(N2);
                    }

                    graph.liens.Add(new Liens(N1, N2));
                }
            }
            return graph;
        }

        public void AfficherGraphe()
        {
            Console.WriteLine("Affichage du graphe :");

            foreach (Liens lien in liens)
            {
                lien.AfficherLiens();
            }
        }
    }
}
