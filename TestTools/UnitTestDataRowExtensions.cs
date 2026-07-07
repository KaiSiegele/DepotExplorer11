using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Data;
using System.Linq;
using System.Diagnostics;
using Tools;

namespace TestTools
{
    /// <summary>
    /// Summary description for UnitDataRowExtensions
    /// </summary>
    [TestClass]
    public class UnitTestDataRowExtensions
    {
        public UnitTestDataRowExtensions()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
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

        #region Additional test attributes
        //
        // You can use the following additional attributes as you write your tests:
        //
        // Use ClassInitialize to run code before running the first test in the class
        // [ClassInitialize()]
        // public static void MyClassInitialize(TestContext testContext) { }
        //
        // Use ClassCleanup to run code after all tests in a class have run
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Use TestInitialize to run code before running each test 
        [TestInitialize()]
        public void CreateAusgabenTabelle()
        {
            _ausgaben = new Ausgaben();
        }

        // Use TestCleanup to run code after each test has run
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestGetDoubleValue()
        {
            CheckFields(typeof(double), "Preis", "Categorie", "MwstSatz");

            DataRow row = _ausgaben.GetAusgabe("Aldi");
            Assert.IsNotNull(row, "Zeile gefunden");

            double preis1 = row.GetDoubleValue("Preis");
            double preis2 = row.GetDoubleValue("Preis", 10.0);
            double mwstSatz1 = row.GetDoubleValue("MwstSatz");
            double mwstSatz2 = row.GetDoubleValue("MwstSatz", 15.0);
            int oldCategorie = row.GetIntValue("Categorie");
            double categorie1 = row.GetDoubleValue("Categorie");
            double categorie2 = row.GetDoubleValue("Categorie", 1.0);
            int newCategorie = row.GetIntValue("Categorie");

            Assert.AreEqual(18.0, preis1, "Richtiger Preis gefunden");
            Assert.AreEqual(18.0, preis2, "Richtiger Preis gefunden, Übergabe-Default nicht verwendet");
            Assert.AreEqual(0.0, mwstSatz1, "Mwst-Satz nicht gefunden und Standard-Default verwendet");
            Assert.AreEqual(15.0, mwstSatz2, "Mwst-Satz nicht gefunden und Übergabe-Default verwendet");
            Assert.AreEqual(0.0, categorie1, "Categorie vom falschen Typ und Standard-Default verwendet");
            Assert.AreEqual(1.0, categorie2, "Categorie vom falschen Typ und Übergabe-Default verwendet");
            Assert.AreEqual(oldCategorie, newCategorie, "Categorie trotz Fehler gleichgeblieben");
        }

        [TestMethod]
        public void TestGetIntegerValue()
        {
            CheckFields(typeof(int), "Categorie", "Datum", "Einteilung");

            DataRow row = _ausgaben.GetAusgabe("Heimann");
            Assert.IsNotNull(row, "Zeile gefunden");

            int categorie1 = row.GetIntValue("Categorie");
            int categorie2 = row.GetIntValue("Categorie", 1);
            int einteilung1 = row.GetIntValue("Einteilung");
            int einteilung2 = row.GetIntValue("Einteilung", 4);
            double oldPreis = row.GetDoubleValue("Preis");
            int preis1 = row.GetIntValue("Preis");
            int preis2 = row.GetIntValue("Preis", 10);
            double newPreis = row.GetDoubleValue("Preis");

            Assert.AreEqual(2, categorie1, "Richtige Categorie gefunden");
            Assert.AreEqual(2, categorie2, "Richtige Categorie gefunden, Übergabe-Default nicht verwendet");
            Assert.AreEqual(0, einteilung1, "Einteilung nicht gefunden und Standard-Default verwendet");
            Assert.AreEqual(4, einteilung2, "Einteilung nicht gefunden und Übergabe-Default verwendet");
            Assert.AreEqual(0, preis1, "Preis vom falschen Typ und Standard-Default verwendet");
            Assert.AreEqual(10, preis2, "Preis vom falschen Typ und Übergabe-Default verwendet");
            Assert.AreEqual(oldPreis, newPreis, "Preis trotz Fehler gleichgeblieben");
        }

        [TestMethod]
        public void TestGetDateValue()
        {
            CheckFields(typeof(DateTime), "Datum", "Categorie", "Verbuchung");

            DateTime defDate = new DateTime(2017, 1, 1);
            DateTime correktDate = new DateTime(2017, 1, 27);

            DataRow row = _ausgaben.GetAusgabe("Fressnapf");
            Assert.IsNotNull(row, "Zeile gefunden");

            DateTime datum1 = row.GetDateValue("Datum");
            DateTime datum2 = row.GetDateValue("Datum", defDate);
            DateTime buchungsDatum1 = row.GetDateValue("Verbuchung");
            DateTime buchungsDatum2 = row.GetDateValue("Verbuchung", defDate);
            double oldPreis = row.GetDoubleValue("Preis");
            DateTime preis1 = row.GetDateValue("Preis");
            DateTime preis2 = row.GetDateValue("Preis", defDate);
            double newPreis = row.GetDoubleValue("Preis");

            Assert.AreEqual(correktDate, datum1, "Richtiges Datum gefunden");
            Assert.AreEqual(correktDate, datum2, "Richtiges Datum gefunden, Übergabe-Default nicht verwendet");
            Assert.AreEqual(DateTime.Today, buchungsDatum1, "Buchungsdatum nicht gefunden und Standard-Default verwendet");
            Assert.AreEqual(defDate, buchungsDatum2, "Buchungsdatum nicht gefunden und Übergabe-Default verwendet");
            Assert.AreEqual(DateTime.Today, preis1, "Preis vom falschen Typ und Standard-Default verwendet");
            Assert.AreEqual(defDate, preis2, "Preis vom falschen Typ und Übergabe-Default verwendet");
            Assert.AreEqual(oldPreis, newPreis, "Preis trotz Fehler gleichgeblieben");
        }

        [TestMethod]
        public void TestSetDoubleValue()
        {
            CheckFields(typeof(double), "Preis", "Datum", "MwstSatz");

            DataRow row = _ausgaben.GetAusgabe("Sky");
            Assert.IsNotNull(row, "Zeile gefunden");

            double newValue = 26.0;

            bool preis = row.SetDoubleValue("Preis", newValue);
            double newPreis = row.GetDoubleValue("Preis");
            DateTime oldDatum = row.GetDateValue("Datum");
            bool datum = row.SetDoubleValue("Datum", newValue);
            DateTime newDatum = row.GetDateValue("Datum");
            bool mwstSatz = row.SetDoubleValue("MwstSatz", newValue);
            double newMwstSatz = row.GetDoubleValue("MwstSatz");

            Assert.IsTrue(preis, "Preis erfolgreich geaendert");
            Assert.AreEqual(newValue, newPreis, "Preis hat neuen Wert");
            Assert.IsFalse(datum, "Datum hat falschen Typ");
            Assert.AreEqual(oldDatum, newDatum, "Datum wurde nicht veraendert");
            Assert.IsFalse(mwstSatz, "MwstSatz nicht gefunden");
            Assert.AreEqual(0.0, newMwstSatz, "MwstSatz immer noch nicht gefunden");
        }

        [TestMethod]
        public void TestSetIntValue()
        {
            CheckFields(typeof(int), "Categorie", "Datum", "Posten");

            DataRow row = _ausgaben.GetAusgabe("Edeka");
            Assert.IsNotNull(row, "Zeile gefunden");

            int newValue = 3;

            bool categorie = row.SetIntValue("Categorie", newValue);
            int newCategorie = row.GetIntValue("Categorie");
            DateTime oldDatum = row.GetDateValue("Datum");
            bool datum = row.SetIntValue("Datum", newValue);
            DateTime newDatum = row.GetDateValue("Datum");
            bool posten = row.SetIntValue("Posten", newValue);
            int newPosten = row.GetIntValue("Posten");

            Assert.IsTrue(categorie, "Categorie erfolgreich geaendert");
            Assert.AreEqual(newValue, newCategorie, "Categorie hat neuen Wert");
            Assert.IsFalse(datum, "Datum hat falschen Typ");
            Assert.AreEqual(oldDatum, newDatum, "Datum wurde nicht veraendert");
            Assert.IsFalse(posten, "Posten nicht gefunden");
            Assert.AreEqual(0, newPosten, "Posten immer noch nicht gefunden");
        }

        [TestMethod]
        public void TestSetDateValue()
        {
            CheckFields(typeof(DateTime), "Datum", "Categorie", "Buchungsdatum");

            DataRow row = _ausgaben.GetAusgabe("Amazon");
            Assert.IsNotNull(row, "Zeile gefunden");

            DateTime newValue = new DateTime(2017, 2, 12);

            bool datum = row.SetDateValue("Datum", newValue);
            DateTime newDatum = row.GetDateValue("Datum");
            int oldCategorie = row.GetIntValue("Categorie");
            bool categorie = row.SetDateValue("Categorie", newValue);
            int newCategorie = row.GetIntValue("Categorie");
            bool buchungsDatum = row.SetDateValue("Buchungsdatum", newValue);
            DateTime newBuchungsDatum = row.GetDateValue("Buchungsdatum");

            Assert.IsTrue(datum, "Datum erfolgreich geaendert");
            Assert.AreEqual(newValue, newDatum, "Datum hat neuen Wert");
            Assert.IsFalse(categorie, "Categorie hat falschen Typ");
            Assert.AreEqual(oldCategorie, newCategorie, "Categorie wurde nicht veraendert");
            Assert.IsFalse(buchungsDatum, "Buchungsdatum nicht gefunden");
            Assert.AreEqual(DateTime.Today, newBuchungsDatum, "Buchungsdatum immer noch nicht gefunden");
        }

        void CheckFields(Type type, string fieldOK, string fieldWrongType, string fieldMissing)
        {
            Assert.IsTrue(_ausgaben.HasColumn(fieldOK, type, true), "Korrektes Feld gefunden");
            Assert.IsTrue(_ausgaben.HasColumn(fieldWrongType, type, false), "Feld mit falschem Typ gefunden");
            Assert.IsFalse(_ausgaben.HasColumn(fieldMissing), "Fehlendes Feld nicht gefunden");
        }

        private Ausgaben _ausgaben = null;
    }
}
