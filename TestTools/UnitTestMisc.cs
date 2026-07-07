using System;
using System.Text;
using Tools;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace TestTools
{
    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestMisc
    /// </summary>
    [TestClass]
    public class UnitTestMisc
    {
        public UnitTestMisc()
        {
            //
            // TODO: Konstruktorlogik hier hinzufügen
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Ruft den Textkontext mit Informationen über
        ///den aktuellen Testlauf sowie Funktionalität für diesen auf oder legt diese fest.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        #region Zusätzliche Testattribute
        //
        // Sie können beim Schreiben der Tests folgende zusätzliche Attribute verwenden:
        //
        // Verwenden Sie ClassInitialize, um vor Ausführung des ersten Tests in der Klasse Code auszuführen.
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Verwenden Sie ClassCleanup, um nach Ausführung aller Tests in einer Klasse Code auszuführen.
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Mit TestInitialize können Sie vor jedem einzelnen Test Code ausführen. 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Mit TestCleanup können Sie nach jedem Test Code ausführen.
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestGetNamesAsStringV1()
        {
            const string delimiter = " . ";

            List<string> oneName = new List<string> { "Peter" };

            Assert.AreEqual("Peter", Misc.GetNamesAsString(oneName, delimiter));

            List<string> threeNames = new List<string> { "Peter", "Paul", "Mary" };        

            Assert.AreEqual("Peter . Paul . Mary", Misc.GetNamesAsString(threeNames, delimiter));
        }

        [TestMethod]
        public void TestGetNamesAsStringV2()
        {
            List<string> names = new List<string> { "Peter", "Paul", "Mary" };

            const string delimiter = ".";

            Assert.AreEqual("Peter.Paul.Mary", Misc.GetNamesAsString(names, false, false, delimiter));
            Assert.AreEqual(".Peter.Paul.Mary", Misc.GetNamesAsString(names, true, false, delimiter));
            Assert.AreEqual("Peter.Paul.Mary.", Misc.GetNamesAsString(names, false, true, delimiter));
            Assert.AreEqual(".Peter.Paul.Mary.", Misc.GetNamesAsString(names, true, true, delimiter));
        }

        [TestMethod]
        public void TestGetNamesAsStringV3()
        {
            const string delimiter = ", ";
            const string lastDelimiter = " und ";

            List<string> oneName = new List<string> { "Peter" };

            Assert.AreEqual("Peter", Misc.GetNamesAsString(oneName, delimiter, lastDelimiter));

            List<string> twoNames = new List<string> { "Peter", "Paul" };

            Assert.AreEqual("Peter und Paul", Misc.GetNamesAsString(twoNames, delimiter, lastDelimiter));

            List<string> threeNames = new List<string> { "Peter", "Paul", "Mary" };

            Assert.AreEqual("Peter, Paul und Mary", Misc.GetNamesAsString(threeNames, delimiter, lastDelimiter));
        }


        [TestMethod]
        public void TestGetIdsAsStringV1()
        {
            List<int> shortList = new List<int> { 1, 2, 3, 4 };
            List<int> longList = new List<int> { 1, 2, 3, 4, 5, 6, 7 };

            Assert.AreEqual("1, 2, 3, 4", Misc.GetIdsAsString(shortList));
            Assert.AreEqual("1 2 3 4", Misc.GetIdsAsString(shortList, " "));
            Assert.AreEqual("1, 2, 3, 4, 5, 6, 7", Misc.GetIdsAsString(longList));
        }

        [TestMethod]
        public void TestGetIdsAsStringV2()
        {
            List<int> shortList = new List<int> { 1, 2, 3, 4 };
            List<int> longList = new List<int> { 1, 2, 3, 4, 5, 6, 7 };

            Assert.AreEqual("1, 2, 3, 4", Misc.GetIdsAsString(shortList, 5));
            Assert.AreEqual("1, 2, 3, 4", Misc.GetIdsAsString(shortList, 4));
            Assert.AreEqual("1, 2, 3 ...", Misc.GetIdsAsString(shortList, 3));
            Assert.AreEqual("1, 2, 3 etc", Misc.GetIdsAsString(shortList, 3, "etc"));

            Assert.AreEqual("1, 2, 3, 4, 5, 6, 7", Misc.GetIdsAsString(longList, 8));
            Assert.AreEqual("1, 2, 3, 4, 5, 6, 7", Misc.GetIdsAsString(longList, 7));
            Assert.AreEqual("1, 2, 3, 4 ...", Misc.GetIdsAsString(longList, 4));
            Assert.AreEqual("1.2.3.4 etc", Misc.GetIdsAsString(longList, 4, "etc", "."));
        }

        [TestMethod]
        public void TestGetNumberDescription()
        {
            string descSingular = "Gans";
            string descPlural = "Gänse";

            Assert.IsTrue(Misc.GetNumberDescription(0, descSingular, descPlural) == "0 Gänse");
            Assert.IsTrue(Misc.GetNumberDescription(1, descSingular, descPlural) ==  "1 Gans");
            Assert.IsTrue(Misc.GetNumberDescription(12, descSingular, descPlural) == "12 Gänse");
        }

        [TestMethod]
        public void TestGetDoubles()
        {
            Action<string, IEnumerable<int>, IEnumerable<int>> execTest = (testCase, testValues, expectedDoubles) =>
            {
                bool expectedResult = (expectedDoubles != null);
                List<int> calculatedDoubles = new List<int>();
                bool result = Misc.GetDoubles(testValues, calculatedDoubles);
                Assert.IsTrue(result == expectedResult, testCase);
                if (expectedResult)
                {
                    Assert.IsTrue(calculatedDoubles.Count() == expectedDoubles.Count(), testCase);
                    Assert.IsTrue(calculatedDoubles.All(cv => (expectedDoubles.Count(ev => ev == cv) == 1)), testCase);
                }
            };

            List<int> values1 = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
            List<int> values2 = new List<int> { 1, 3, 3, 4, 5, 6, 7, 8 };
            List<int> values3 = new List<int> { 6, 3, 3, 4, 5, 6, 7, 8 };
            List<int> values4 = new List<int> { 6, 3, 7, 4, 4, 6, 7, 3 };

            execTest("Leere Liste", new List<int>(), null);
            execTest("Ein Element", new List<int> { 1 }, null);
            execTest("Zwei Unterschiedliche", new List<int> { 1, 2 }, null);
            execTest("Zwei Gleiche", new List<int> { 1, 1 }, new List<int> { 1 });
            
            execTest("Nur Unterschiedliche", values1, null);
            execTest("Unterschiedliche und zwei Gleiche", values2, new List<int> { 3 });
            execTest("Unterschiedliche und mehrere Gleiche", values3, new List<int> { 3, 6 });
            execTest("Nur Gleiche", values4, new List<int> { 3, 4, 6, 7 });
        }
    }
}
