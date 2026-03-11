using Microsoft.VisualStudio.TestTools.UnitTesting;
using PbsiGraoheC_;
using System;
using System.Collections.Generic;
using System.IO;

namespace PbsiGraoheC_.Tests
{
    [TestClass()]
    public class GraphTests
    {
        private string tempFilePath;
        private Graph graph;

        [TestInitialize]
        public void Setup()
        {
            tempFilePath = Path.GetTempFileName();
            File.WriteAllText(tempFilePath, "1 2\n2 3\n3 4\n4 1");
            graph = Graph.CreerGraph(tempFilePath);
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);
        }

        [TestMethod()]
        public void CreerGraphTest()
        {
            Assert.IsNotNull(graph, "Le graphe ne devrait pas être null");
        }

        [TestMethod()]
        public void AfficherGrapheTest()
        {
            using (StringWriter sw = new StringWriter())
            {
                Console.SetOut(sw);
                graph.AfficherGraphe();
                string result = sw.ToString().Trim();
                Assert.IsTrue(result.Contains("Noeud1 ↔ Noeud2"), "L'affichage du graphe ne contient pas les liens attendus");
            }
        }
    }
}
