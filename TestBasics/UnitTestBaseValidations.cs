using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Basics;
using TestBasics;
using RecordsCollectionData;

namespace TestValidations
{     /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestBaseValidations
    /// </summary>
    [TestClass]
    public class UnitTestBaseValidations
    {
        public UnitTestBaseValidations()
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
            records = new Records();

            records.FillRecords();

            Record.AddValidations();
        }

        //
        // Verwenden Sie ClassCleanup, um nach Ausführung aller Tests in einer Klasse Code auszuführen.
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Mit TestInitialize können Sie vor jedem einzelnen Test Code ausführen. 
        // [TestInitialize()]
        // public void MyTestInitialize() { }
        //
        // Mit TestCleanup können Sie nach jedem einzelnen Test Code ausführen.
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

        [TestMethod]
        public void TestMissingValidation()
        {
            Record record = records.GetRecord(3);

            string error = string.Empty;
            bool missing1 = BaseValidations.ValidateInput("Collection", false, record, ref error);
            bool missing2 = BaseValidations.ValidateInput("Members", 6, record, ref error);
            bool missing3 = BaseValidations.ValidateInput("Index", DateTime.Now, record, ref error);

            Assert.IsTrue(missing1, "Feld vorhanden aber keine Validation");
            Assert.IsTrue(missing2, "Feld nicht vorhanden aber Validation bei Record's");
            Assert.IsTrue(missing3, "Feld und Validation nicht vorhanden");
        }

 
        [TestMethod]
        public void TestStringValidation()
        {
            Record record = records.GetRecord(4);

            string error = string.Empty;
            bool ok = BaseValidations.ValidateInput("Name", record.Name, record, ref error);
            bool wrong1 = BaseValidations.ValidateInput("Name", "4", record, ref error);
            bool wrong2 = BaseValidations.ValidateInput("Name", "Invasion of your privacy", record, ref error);
            bool wrong3 = BaseValidations.ValidateInput("Name", string.Empty, record, ref error);

            Assert.IsTrue(ok, "Titel OK");
            Assert.IsFalse(wrong1, "Titel zu kurz");
            Assert.IsFalse(wrong2, "Titel zu lang");
            Assert.IsFalse(wrong3, "Zeichenkette leer");
        }

        [TestMethod]
        public void TestUniqueNameValidation()
        {
            Interprets interprets = new Interprets();
            interprets.FillInterprets();
            Interpret interpret = interprets.GetInterpret(5);
            BaseValidations.AddValidation<Interpret>(new UniqueNameValidation("Name", "Name", 4, 14, interprets));

            string error = string.Empty;
            bool ok1 = BaseValidations.ValidateInput("Name", "Forigner", interpret, ref error);
            bool ok2 = BaseValidations.ValidateInput("Name", "Foreigner", interpret, ref error);
            bool wrong1 = BaseValidations.ValidateInput("Name", "U2", interpret, ref error);
            bool wrong2 = BaseValidations.ValidateInput("Name", "Tom Petty & the Heartbreakers", interpret, ref error);
            bool wrong3 = BaseValidations.ValidateInput("Name", "Heart", interpret, ref error);

            Assert.IsTrue(ok1, "Name geändert");
            Assert.IsTrue(ok2, "Name geändert, aber gleicher Datensatz");
            Assert.IsFalse(wrong1, "Name zu kurz");
            Assert.IsFalse(wrong2, "Name zu lang");
            Assert.IsFalse(wrong3, "Name schon vorhanden");
        }

        [TestMethod]
        public void TestEnumValidation()
        {
            Record record = records.GetRecord(2);

            string error = string.Empty;
            bool ok1 = BaseValidations.ValidateInput("Genre", Genre.HardRock, record, ref error);
            bool ok2 = BaseValidations.ValidateInput("Genre", "HardRock", record, ref error);
            bool wrong1 = BaseValidations.ValidateInput("Genre", Genre.None, record, ref error);
            bool wrong2 = BaseValidations.ValidateInput("Genre", "Hartrock", record, ref error);

            Assert.IsTrue(ok1, "Auswahl OK");
            Assert.IsTrue(ok2, "Auswahl als Text OK");
            Assert.IsFalse(wrong1, "Auswahl default nicht erlaubt");
            Assert.IsFalse(wrong2, "Auswahl als Text falsch");
        }


        [TestMethod]
        public void TesLinkValidation()
        {
            Record record = new Record(17, "Hysteria", Genre.HardRock, 4, new DateTime(1987, 8, 3), 4.5, false);
            string error = string.Empty;

            bool ok = BaseValidations.ValidateInput("Interpret", 4, record, ref error);
            bool wrong = BaseValidations.ValidateInput("Interpret", BaseObject.NotSpecified, record, ref error);

            Assert.IsTrue(ok, "Neuer Interpret ist OK");
            Assert.IsFalse(wrong, "Unbekannter Interpret nicht erlaubt");
        }

        static private Records records = null;
    }
}
