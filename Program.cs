namespace PbsiGraoheC_
{
    public class Program
    {        
        static void Main(string[] args)
        {
            Graph graph = new Graph();
            graph = Graph.CreerGraph("soc - karate.txt");
            GraphMatrice graphM = new GraphMatrice("soc - karate.txt");     ///Création des graphs a partir du fichier .mtx changer en .txt

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("------------------------------------- Affichge ligne ----------------------------------------\n"); ///Affichage console
            Console.ResetColor();           

            graph.AfficherGraphe();         ///Affichage graphe ligne
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("------------------------------------- Affichge Matrice --------------------------------------\n"); ///Affichage console
            Console.ResetColor();

            graphM.AfficherMatrice();       ///Affichage graph matrice
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ordre des sommets visités BFS : \n");    ///Affichage console
            Console.ResetColor();         
            
            bool connexe = graphM.BFS(0);                                              ///Affichage oredre de passage BFS
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ordre de passage DFS :\n");              ///Affichage console
            Console.ResetColor();

            graphM.DFS(0);                                              ///Affichege ordrede passage DFS
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Connexe : \n");                            ///Affichage console
            Console.ResetColor();

            if(connexe) { Console.WriteLine("Ce graph est connexe."); }   ///Affichage connexe
            else { Console.WriteLine("Ce graph n'est pas connexe."); }
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Cycle : \n");                            ///Affichage console
            Console.ResetColor();

            if(graphM.RechercheCycle(0))
            {
                Console.WriteLine("Ce graph contient au moins un cycle.");   
            }                                                                
            else 
            {                                                             ///Affichage cycle
                Console.WriteLine("Ce graph ne contient pas de cycle.");
            }
            VisualGraph graphV = new VisualGraph(graphM, 1200, 1200);
            graphV.DessineGraph();
        }
    }
}
