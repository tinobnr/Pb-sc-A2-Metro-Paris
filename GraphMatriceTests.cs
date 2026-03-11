using Microsoft.VisualStudio.TestTools.UnitTesting;
using PbsiGraoheC_;
using System;
using System.IO;

namespace PbsiGraoheC_.Tests
{
    [TestClass()]
    public class GraphMatriceTests
    {
        private string CreateTempGraphFile(string content)
        {
            string path = Path.GetTempFileName();
            File.WriteAllText(path, content);
            return path;
        }

        [TestMethod()]
        public void GraphMatriceTest()
        {
            string fileContent = "% Test Graph\n3 3 3\n1 2\n2 3\n3 1";
            string filePath = CreateTempGraphFile(fileContent);

            GraphMatrice graph = new GraphMatrice(filePath);

            Assert.AreEqual(3, graph.nbNoeud);
            Assert.AreEqual(1, graph.graphMat[0, 1]);
            Assert.AreEqual(1, graph.graphMat[1, 2]);
            Assert.AreEqual(1, graph.graphMat[2, 0]);
        }

        [TestMethod()]
        public void BFSTest()
        {
            string fileContent = "% Test Graph\n3 3 3\n1 2\n2 3\n3 1";
            string filePath = CreateTempGraphFile(fileContent);

            GraphMatrice graph = new GraphMatrice(filePath);
            bool isConnected = graph.BFS(0);

            Assert.IsTrue(isConnected);
        }

        [TestMethod()]
        public void DFSTest()
        {
            string fileContent = "% Test Graph\n3 3 3\n1 2\n2 3\n3 1";
            string filePath = CreateTempGraphFile(fileContent);

            GraphMatrice graph = new GraphMatrice(filePath);

            try
            {
                graph.DFS(0);
            }
            catch (Exception ex)
            {
                Assert.Fail("DFS a levé une exception : " + ex.Message);
            }
        }

        [TestMethod()]
        public void RechercheCycleTest()
        {
            string fileContent = "% Test Graph\n3 3 3\n1 2\n2 3\n3 1";
            string filePath = CreateTempGraphFile(fileContent);

            GraphMatrice graph = new GraphMatrice(filePath);
            bool hasCycle = graph.RechercheCycle(0);

            Assert.IsTrue(hasCycle);
        }
    }
}
