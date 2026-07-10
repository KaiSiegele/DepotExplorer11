using System;
using System.Text;
using System.Collections.Generic;
using Basics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestValidations
{
    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestDateRangeValidation
    /// </summary>
    [TestClass]
    public class UnitTestDateRangeValidation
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
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, true, LetzterSommertag, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsTrue(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsTrue(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingLowerLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, true, LetzterSommertag, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsTrue(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsFalse(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingUpperLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, false, LetzterSommertag, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsFalse(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsTrue(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestClosedRangeIncludingNoLimits()
        {
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, false, LetzterSommertag, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsFalse(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsFalse(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeIncludingLowerLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, true, true);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsTrue(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsTrue(CheckInput(LetzterSommertag));
            Assert.IsTrue(CheckInput(Herbstanfang));
            Assert.IsTrue(CheckInput(Weihnachten));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingLowerLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", ErsterSommertag, true, false);

            Assert.IsFalse(CheckInput(Urknall));
            Assert.IsFalse(CheckInput(Rosenmontag));
            Assert.IsFalse(CheckInput(Fruehlingsende));
            Assert.IsFalse(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsTrue(CheckInput(LetzterSommertag));
            Assert.IsTrue(CheckInput(Herbstanfang));
            Assert.IsTrue(CheckInput(Weihnachten));
            Assert.IsTrue(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeIncludingUpperLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", LetzterSommertag, false, true);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(Rosenmontag));
            Assert.IsTrue(CheckInput(Fruehlingsende));
            Assert.IsTrue(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsTrue(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingUpperLimit()
        {
            validation = new DateRangeValidation("Tag", "Tag", LetzterSommertag, false, false);

            Assert.IsTrue(CheckInput(Urknall));
            Assert.IsTrue(CheckInput(Rosenmontag));
            Assert.IsTrue(CheckInput(Fruehlingsende));
            Assert.IsTrue(CheckInput(ErsterSommertag));
            Assert.IsTrue(CheckInput(ZweiterSommertag));
            Assert.IsTrue(CheckInput(Friedensfest));
            Assert.IsTrue(CheckInput(VorletzterSommertag));
            Assert.IsFalse(CheckInput(LetzterSommertag));
            Assert.IsFalse(CheckInput(Herbstanfang));
            Assert.IsFalse(CheckInput(Weihnachten));
            Assert.IsFalse(CheckInput(SanktNimmerleinsTag));
        }

        bool CheckInput(DateTime tag)
        {
            string message = String.Empty;
            var testObject = new TestDateObject();
            testObject.Tag = tag;
            return validation.ValidateInput(tag, testObject, ref message);
        }

        readonly DateTime Urknall = DateTime.MinValue;
        readonly DateTime Rosenmontag = new DateTime(2026, 2, 16);
        readonly DateTime Fruehlingsende = new DateTime(2026, 6, 20);
        readonly DateTime ErsterSommertag = new DateTime(2026, 6, 21);
        readonly DateTime ZweiterSommertag = new DateTime(2026, 6, 22);
        readonly DateTime Friedensfest = new DateTime(2026, 8, 1);
        readonly DateTime VorletzterSommertag = new DateTime(2026, 9, 21);
        readonly DateTime LetzterSommertag = new DateTime(2026, 9, 22);
        readonly DateTime Herbstanfang = new DateTime(2026, 9, 23);
        readonly DateTime Weihnachten = new DateTime(2026, 12, 24);
        readonly DateTime SanktNimmerleinsTag = DateTime.MaxValue;

        DateRangeValidation validation = null;
    }

    class TestDateObject : BaseObject
    {
        public DateTime Tag { get; set; }
    }
}
