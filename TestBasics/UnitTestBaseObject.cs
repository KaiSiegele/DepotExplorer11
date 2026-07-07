using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TestBasics;
using RecordsCollectionData;

namespace TestObjects
{
    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestBaseObject
    /// </summary>
    [TestClass]
    public class UnitTestBaseObject
    {
        public UnitTestBaseObject()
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
        [ClassInitialize()]
        public static void CreateData(TestContext testContext)
        {
            //records = new Records();
        }

        //
        // Verwenden Sie ClassCleanup, um nach Ausführung aller Tests in einer Klasse Code auszuführen.
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Mit TestInitialize können Sie vor jedem einzelnen Test Code ausführen. 
        [TestInitialize()]
        public void RefreshData()
        {
            records = new Records();
            records.FillRecords();
        }

        //
        // Mit TestCleanup können Sie nach jedem einzelnen Test Code ausführen.
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestGetValueWithoutType()
        {
            Record testRecord = records.GetRecord(1);

            object id = testRecord.GetValue("Id");
            object name = testRecord.GetValue("Name");
            object genre = testRecord.GetValue("Genre");
            object releaseDate = testRecord.GetValue("ReleaseDate");
            object stars = testRecord.GetValue("Stars");
            object collection = testRecord.GetValue("Collection");
            object label = testRecord.GetValue("Label");

            Assert.IsTrue(Helper.IsInteger("Id", id, 1));
            Assert.IsTrue(Helper.IsString("Name", name, "Pump"));
            Assert.IsTrue(Helper.IsEnum<Genre>("Genre", genre, Genre.HardRock));
            Assert.IsTrue(Helper.IsDateTime("ReleaseDate", releaseDate, new DateTime(1989, 10, 1)));
            Assert.IsTrue(Helper.IsDouble("Stars", stars, 4.0));
            Assert.IsTrue(Helper.IsBool("Collection", collection, false));
            Assert.IsNull(label);
        }

        [TestMethod]
        public void TestGetValueWithType()
        {
            Record testRecord = records.GetRecord(2);

            object id = testRecord.GetValue("Id", typeof(int));
            object noId = testRecord.GetValue("Id", typeof(string));
            object name = testRecord.GetValue("Name", typeof(string));
            object noName = testRecord.GetValue("Name", typeof(DateTime));
            object genre = testRecord.GetValue("Genre", typeof(Genre));
            object noGenre = testRecord.GetValue("Genre", typeof(int));
            object releaseDate = testRecord.GetValue("ReleaseDate", typeof(DateTime));
            object noReleaseDate = testRecord.GetValue("ReleaseDate", typeof(double));
            object stars = testRecord.GetValue("Stars", typeof(double));
            object noStars = testRecord.GetValue("Stars", typeof(int));
            object collection = testRecord.GetValue("Collection", typeof(bool));
            object noCollection = testRecord.GetValue("Collection", typeof(int));
            object noPrice = testRecord.GetValue("Label", typeof(string));

            Assert.IsTrue(Helper.IsInteger("Id", id, 2));
            Assert.IsTrue(Helper.IsString("Name", name, "Best Of"));
            Assert.IsTrue(Helper.IsEnum<Genre>("Genre", genre, Genre.Rock));
            Assert.IsTrue(Helper.IsDateTime("ReleaseDate", releaseDate, new DateTime(1985, 7, 1)));
            Assert.IsTrue(Helper.IsDouble("Stars", stars, 4.5));
            Assert.IsTrue(Helper.IsBool("Collection", collection, true));

            Assert.IsNull(noId);
            Assert.IsNull(noName);
            Assert.IsNull(noGenre);
            Assert.IsNull(noReleaseDate);
            Assert.IsNull(noStars);
            Assert.IsNull(noCollection);
            Assert.IsNull(noPrice);
        }

        [TestMethod]
        public void TestEquals()
        {
            Record testRecord1 = records.GetRecord(1);
            Record testRecord2 = records.GetRecord(2);
            
            // Objekte gleich
            bool ok1 = testRecord1.Equals(testRecord1);

            Assert.IsTrue(ok1);

            // Unterschiedliche Objekte
            bool wrong1 = testRecord1.Equals(testRecord2);
            Assert.IsFalse(wrong1);

            // Vergleich mit Null
            bool wrong2 = testRecord1.Equals(null);
            Assert.IsFalse(wrong2);

            // Unterschiedliche Typen
            Interpret tinaTurner = new Interpret(1, "Tina Turner", Country.USA, 4, DateTime.Now);
            bool wrong1b = testRecord1.Equals(tinaTurner);
            bool wrong2b = tinaTurner.Equals(testRecord2);

            Assert.IsFalse(wrong1b);
            Assert.IsFalse(wrong2b);
        }

        [TestMethod]
        public void TestSetValue()
        {
            Record testRecord = new Record(1, "Bristol", Genre.HardRock, 9, new DateTime(1977, 1, 1), 4.0, true);

            bool oK1 = testRecord.SetValue("Name", typeof(string), "Boston");
            bool wrong1 = testRecord.SetValue("Name", typeof(int), "Kansas");

            bool oK2 = testRecord.SetValue("Genre", typeof(Genre), Genre.Rock);
            bool wrong21 = testRecord.SetValue("Genre", typeof(string), Genre.Schlager);
            bool wrong22 = testRecord.SetValue("Genre", typeof(Genre), "HardRock");

            bool oK3 = testRecord.SetValue("Interpret", typeof(int), 3);
            bool wrong31 = testRecord.SetValue("Interpret", typeof(string), 14);
            bool wrong32 = testRecord.SetValue("Interpret", typeof(int), "Aerosmith");

            bool oK4 = testRecord.SetValue("ReleaseDate", typeof(DateTime), new DateTime(1976, 12, 1));
            bool wrong4 = testRecord.SetValue("ReleaseDate", typeof(int), new DateTime(1976, 1, 1));

            bool oK5 = testRecord.SetValue("Stars", typeof(Double), 4.5);
            bool wrong5 = testRecord.SetValue("Stars", typeof(int), 4);

            bool oK6 = testRecord.SetValue("Collection", typeof(bool), false);
            bool wrong6 = testRecord.SetValue("Collection", typeof(bool), "Jawohl");

            Assert.IsTrue(oK1);
            Assert.IsTrue(oK2);
            Assert.IsTrue(oK3);
            Assert.IsTrue(oK4);
            Assert.IsTrue(oK5);
            Assert.IsTrue(oK6);

            Assert.IsFalse(wrong1);
            Assert.IsFalse(wrong21);
            Assert.IsFalse(wrong22);
            Assert.IsFalse(wrong31);
            Assert.IsFalse(wrong32);
            Assert.IsFalse(wrong4);
            Assert.IsFalse(wrong5);
            Assert.IsFalse(wrong6);

            Record otherTestRecord = records.GetRecord(3);

            Assert.AreEqual(testRecord.Name, otherTestRecord.Name);
            Assert.AreEqual(testRecord.Genre, otherTestRecord.Genre);
            Assert.AreEqual(testRecord.Interpret, otherTestRecord.Interpret);
            Assert.AreEqual(testRecord.ReleaseDate, otherTestRecord.ReleaseDate);
            Assert.AreEqual(testRecord.Stars, otherTestRecord.Stars);
            Assert.AreEqual(testRecord.Collection, otherTestRecord.Collection);
        }

        private Records records = null;
    }
}
