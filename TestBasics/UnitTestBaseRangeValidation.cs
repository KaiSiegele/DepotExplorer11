using System;
using System.Text;
using System.Collections.Generic;
using Basics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestValidations
{
    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestBaseRangeValidation
    /// </summary>
    [TestClass]
    public class UnitTestBaseRangeValidation
    {
        public UnitTestBaseRangeValidation()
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
        public void TestClosedRangeIncludingBothLimits()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, true, WestfaelischerFrieden, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, true, WestfaelischerFrieden, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, false, WestfaelischerFrieden, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }
        [TestMethod]
        public void TestClosedRangeIncludingNoLimits()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, false, WestfaelischerFrieden, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        bool CheckInput(int jahr)
        {
            string message = String.Empty;
            Ereignis ereignis = new Ereignis();
            ereignis.Jahr = jahr;
            return validation.ValidateInput(jahr, ereignis, ref message);
        }

        [TestMethod]
        public void TestOpenRangeIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, true, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsTrue(CheckInput(Mondlandung));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", PragerFensterSturz, true, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(PragerFensterSturz - 1));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsTrue(CheckInput(Mondlandung));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", WestfaelischerFrieden, false, true);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(EntdeckungAmerikas));
            Assert.IsTrue(CheckInput(PragerFensterSturz - 1));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", WestfaelischerFrieden, false, false);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(EntdeckungAmerikas));
            Assert.IsTrue(CheckInput(PragerFensterSturz - 1));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(PragerFensterSturz + 1));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden - 1));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden + 1));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        readonly int Urknall = int.MinValue;
        readonly int EntdeckungAmerikas = 1492;
        readonly int PragerFensterSturz = 1618;
        readonly int ErmordungWallensteins = 1633;
        readonly int WestfaelischerFrieden = 1648;
        readonly int Mondlandung = 1969;
        readonly int SanktNimmerleinsTag = int.MaxValue;

        IntegerRangeValidation validation = null;
    }
    class Ereignis : BaseObject
    {
        public int Jahr { get; set; }
    }

}
