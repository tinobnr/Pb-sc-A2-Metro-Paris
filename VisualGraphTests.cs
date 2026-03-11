using Microsoft.VisualStudio.TestTools.UnitTesting;
using PbsiGraoheC_;
using System;
using System.IO;
using System.Drawing;

namespace PbsiGraoheC_.Tests
{
    [TestClass()]
    public class VisualGraphTests
    {
        private GraphMatrice graph;
        private VisualGraph visualGraph;
        private string tempDirectory;
        private string imagePath;

        [TestInitialize]
        public void Setup()
        {
            // Création d'un graphe simple en mémoire
            string tempFile = Path.GetTempFileName();
            File.WriteAllText(tempFile, "4 4 4\n1 2\n2 3\n3 4\n4 1");

            graph = new GraphMatrice(tempFile);
            visualGraph = new VisualGraph(graph, 500, 500);

            tempDirectory = Path.Combine(Directory.GetCurrentDirectory(), "TempImages");
            Directory.CreateDirectory(tempDirectory);
            imagePath = Path.Combine(tempDirectory, "ImageGraph.png");
        }

        [TestCleanup]
        public void Cleanup()
        {
            if (File.Exists(imagePath))
                File.Delete(imagePath);
            if (Directory.Exists(tempDirectory))
                Directory.Delete(tempDirectory, true);
        }

        [TestMethod()]
        public void VisualGraphTest()
        {
            Assert.IsNotNull(visualGraph, "L'objet VisualGraph ne devrait pas être null");
        }

        [TestMethod()]
        public void DessineGraphTest()
        {
            visualGraph.DessineGraph(tempDirectory);

            Assert.IsTrue(File.Exists(imagePath), "L'image du graphe n'a pas été générée");

            using (Bitmap bitmap = new Bitmap(imagePath))
            {
                Assert.AreEqual(500, bitmap.Width, "La largeur de l'image n'est pas correcte");
                Assert.AreEqual(500, bitmap.Height, "La hauteur de l'image n'est pas correcte");
            }
        }
    }
}
