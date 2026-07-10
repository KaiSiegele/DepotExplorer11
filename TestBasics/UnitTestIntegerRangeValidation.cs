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
    public class UnitTestIntegerRangeValidation
    {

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
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, true, WestfaelischerFrieden, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, true, WestfaelischerFrieden, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, false, WestfaelischerFrieden, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }
        [TestMethod]
        public void TestClosedRangeIncludingNoLimits()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, false, WestfaelischerFrieden, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, true, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsTrue(CheckInput(ErstesFriedensjahr));
            Assert.IsTrue(CheckInput(Mondlandung));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingLowerLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", PragerFensterSturz, true, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(EntdeckungAmerikas));
            Assert.IsFalse(CheckInput(LetztesFriedensjahr));
            Assert.IsFalse(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsTrue(CheckInput(ErstesFriedensjahr));
            Assert.IsTrue(CheckInput(Mondlandung));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", WestfaelischerFrieden, false, true);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(EntdeckungAmerikas));
            Assert.IsTrue(CheckInput(LetztesFriedensjahr));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsTrue(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingUpperLimit()
        {
            validation = new IntegerRangeValidation("Jahr", "Jahr", WestfaelischerFrieden, false, false);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(EntdeckungAmerikas));
            Assert.IsTrue(CheckInput(LetztesFriedensjahr));
            Assert.IsTrue(CheckInput(PragerFensterSturz));
            Assert.IsTrue(CheckInput(FriedrichWinterkoenig));
            Assert.IsTrue(CheckInput(ErmordungWallensteins));
            Assert.IsTrue(CheckInput(UlmerWaffenstillstand));
            Assert.IsFalse(CheckInput(WestfaelischerFrieden));
            Assert.IsFalse(CheckInput(ErstesFriedensjahr));
            Assert.IsFalse(CheckInput(Mondlandung));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        private bool CheckInput(int jahr)
        {
            string message = String.Empty;
            TestIntegerObject testObject = new TestIntegerObject();
            testObject.Jahr = jahr;
            return validation.ValidateInput(jahr, testObject, ref message);
        }

        readonly int Urknall = int.MinValue;
        readonly int EntdeckungAmerikas = 1492;
        readonly int LetztesFriedensjahr = 1617;
        readonly int PragerFensterSturz = 1618;
        readonly int FriedrichWinterkoenig = 1619;
        readonly int ErmordungWallensteins = 1633;
        readonly int UlmerWaffenstillstand = 1647;
        readonly int WestfaelischerFrieden = 1648;
        readonly int ErstesFriedensjahr = 1649;
        readonly int Mondlandung = 1969;
        readonly int SanktNimmerleinsTag = int.MaxValue;

        IntegerRangeValidation validation = null;
    }

    class TestIntegerObject : BaseObject
    {
        public int Jahr { get; set; }
    }

}
