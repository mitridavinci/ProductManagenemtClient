using Exemple_Mvc_Demo.Services;

namespace Exemple_Mvc_Demo.Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [Test]
        public void RecupererLaMoyenneEvaluationEstCorrecte() { 
            IProduitService produitService = new ProduitService();
            var evalutation1 = 2;
            var evalutation2 = 2;

            var resultat = produitService.RecupererLaMoyenneEvaluation(evalutation1, evalutation2);

            Assert.AreEqual(2, resultat);

        }

    }
}