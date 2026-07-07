using System;
using System.Text;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tools;
using System.Data;

namespace TestTools
{
    /// <summary>
    /// Summary description for UnitTestDataTableExtensions
    /// </summary>
    [TestClass]
    public class UnitTestDataTableExtensions
    {
        public UnitTestDataTableExtensions()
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
        public void TestCalculateSum()
        {
            Type correctType = typeof(double);

            Assert.IsTrue(_ausgaben.HasColumn("Preis", correctType, true), "Preis hat den richtigen Typ");
            Assert.IsTrue(_ausgaben.HasColumn("Rabatt", correctType, true), "Rabatt hat den richtigen Typ");
            Assert.IsTrue(_ausgaben.HasColumn("Categorie", correctType, false), "Categorie hat nicht den richtigen Typ");
            Assert.IsFalse(_ausgaben.HasColumn("MwstSatz"), "MwstSatz nicht gefunden");

            double sumPreis = _ausgaben.Table.CalculateSum("Preis");
            double sumRabatt = _ausgaben.Table.CalculateSum("Rabatt");
            double sumCategorie = _ausgaben.Table.CalculateSum("Categorie");
            double sumMwstSatz = _ausgaben.Table.CalculateSum("MwstSatz");

            Assert.AreEqual(103.5, sumPreis, "Summe Preis korrekt berechnet");
            Assert.AreEqual(8.6, sumRabatt, "Summe Rabatt korrekt berechnet");
            Assert.AreEqual(0.0, sumCategorie, "Summe Categorie konnte nicht berechnet werden, falscher Typ");
            Assert.AreEqual(0.0, sumMwstSatz, "Summe MwstSatz konnte nicht berechnet werden, Spalte nicht vorhanden");
        }

        [TestMethod]
        public void TestAddColumn()
        {
            Assert.IsFalse(_ausgaben.HasColumn("Gesamtpreis"), "Gesamtpreis noch nicht vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Preis", typeof(double), true), "Preis schon vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Categorie", typeof(int), true), "Categorie vorhanden");
            Assert.IsFalse(_ausgaben.HasColumn("MwstSatz"), "MwstSatz nicht vorhanden");

            bool gesamtpreis = _ausgaben.Table.AddColumn("Gesamtpreis", "System.Double");
            bool preis = _ausgaben.Table.AddColumn("Rabatt", "System.Double");
            bool categorie = _ausgaben.Table.AddColumn("Categorie", "System.Double");
            bool mwstSatz = _ausgaben.Table.AddColumn("MwstSatz", "WrongType");

            Assert.IsTrue(gesamtpreis, "Neue Spalte Gesamtpreis eingefuegt");
            Assert.IsTrue(_ausgaben.HasColumn("Gesamtpreis", typeof(double), true), "Gesamtpreis hat richtigen Typ");
            Assert.IsFalse(preis, "Preis war schon vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Preis", typeof(double), true), "Preis ist unveraendert");
            Assert.IsFalse(categorie, "Categorie war schon vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Categorie", typeof(int), true), "Categorie ist unveraendert");
            Assert.IsFalse(mwstSatz, "Typbeschreibung war falsch");
            Assert.IsFalse(_ausgaben.HasColumn("MwstSatz"), "MwstSatz immer noch nicht vorhanden");
        }

        [TestMethod]
        public void TestUpdateColumnSum()
        {
            const string calcField = "Ergebnis";
            Type type = typeof(double);

            bool gesamtpreis = _ausgaben.Table.AddColumn(calcField, "System.Double");
            Assert.IsTrue(_ausgaben.HasColumn(calcField, type, true), "Gesamtpreis vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Preis", type, true), "Preis vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Mwst", type, true), "Mwst vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Gesamt", type, true), "Gesamt vorhanden");

            _ausgaben.Table.UpdateColumnSum(calcField, "Preis", "Mwst");

            CheckAllRows(calcField, "Gesamt");
        }

        [TestMethod]
        public void TestUpdateRows()
        {
            const string calcField = "Ergebnis";
            Type type = typeof(double);

            bool gesamtpreis = _ausgaben.Table.AddColumn(calcField, "System.Double");
            Assert.IsTrue(_ausgaben.HasColumn(calcField, type, true), "Gesamtausgabe vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Preis", type, true), "Preis vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Mwst", type, true), "Mwst vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Rabatt", type, true), "Rabatt vorhanden");
            Assert.IsTrue(_ausgaben.HasColumn("Endpreis", type, true), "Endpreis vorhanden");

            var updater = new EndPreisCalculator();
            _ausgaben.Table.UpdateRows(updater);

            CheckAllRows(calcField, "Endpreis");
        }

        class EndPreisCalculator : DataRowUpdater
        {
            public override void Update(DataRow row)
            {
                double preis = row.GetDoubleValue("Preis");
                double mwst = row.GetDoubleValue("Mwst");
                double rabatt = row.GetDoubleValue("Rabatt");
                double endpreis = preis + mwst - rabatt;
                row.SetDoubleValue("Ergebnis", endpreis);
            }
        }

        private void CheckAllRows(string calcField, string compareField)
        {
            IEnumerable<string> beschreibungen = _ausgaben.GetBeschreibungen();
            foreach (string beschreibung in beschreibungen)
            {
                DataRow row = _ausgaben.GetAusgabe(beschreibung);
                Assert.IsNotNull(row, string.Format("{0} nicht gefunden", beschreibung));
                if (row != null)
                {
                    double calcValue = row.GetDoubleValue(calcField);
                    double compareValue = row.GetDoubleValue(compareField);

                    Assert.AreEqual(compareValue, calcValue, string.Format("{0} Werte gleich ({1} == {2})", beschreibung, compareValue, calcValue));
                }
            }
        }

        private Ausgaben _ausgaben = null;
    }
}
