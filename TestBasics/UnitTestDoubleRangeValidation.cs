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
    public class UnitTestDoubleRangeValidation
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
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, true, Braunbaer, true);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsTrue(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsTrue(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestClosedRangeIncludingLowerLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, true, Braunbaer, false);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsTrue(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsFalse(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestClosedRangeIncludingUpperLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, false, Braunbaer, true);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsFalse(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsTrue(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }
        [TestMethod]
        public void TestClosedRangeIncludingNoLimits()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, false, Braunbaer, false);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsFalse(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsFalse(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestOpenRangeIncludingLowerLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, true, true);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsTrue(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsTrue(CheckInput(Braunbaer));
            Assert.IsTrue(CheckInput(MehrAlsBraunbaer));
            Assert.IsTrue(CheckInput(Wisent));
            Assert.IsTrue(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingLowerLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Wildkatze, true, false);

            Assert.IsFalse(CheckInput(MinimalWert));
            Assert.IsFalse(CheckInput(Blaumeise));
            Assert.IsFalse(CheckInput(WenigerAlsWildkatze));
            Assert.IsFalse(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsTrue(CheckInput(Braunbaer));
            Assert.IsTrue(CheckInput(MehrAlsBraunbaer));
            Assert.IsTrue(CheckInput(Wisent));
            Assert.IsTrue(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestOpenRangeIncludingUpperLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Braunbaer, false, true);

            Assert.IsTrue(CheckInput(MinimalWert));
            Assert.IsTrue(CheckInput(Blaumeise));
            Assert.IsTrue(CheckInput(WenigerAlsWildkatze));
            Assert.IsTrue(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsTrue(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }

        [TestMethod]
        public void TestOpenRangeNotIncludingUpperLimit()
        {
            validation = new DoubleRangeValidation("Gewicht", "Gewicht", Braunbaer, false, false);

            Assert.IsTrue(CheckInput(MinimalWert));
            Assert.IsTrue(CheckInput(Blaumeise));
            Assert.IsTrue(CheckInput(WenigerAlsWildkatze));
            Assert.IsTrue(CheckInput(Wildkatze));
            Assert.IsTrue(CheckInput(MehrAlsWildkatze));
            Assert.IsTrue(CheckInput(Luchs));
            Assert.IsTrue(CheckInput(WenigerAlsBraunbaer));
            Assert.IsFalse(CheckInput(Braunbaer));
            Assert.IsFalse(CheckInput(MehrAlsBraunbaer));
            Assert.IsFalse(CheckInput(Wisent));
            Assert.IsFalse(CheckInput(MaximalWert));
        }

        private bool CheckInput(double gewicht)
        {
            string message = String.Empty;
            TestDoubleObject ereignis = new TestDoubleObject();
            ereignis.Gewicht = gewicht;
            return validation.ValidateInput(gewicht, ereignis, ref message);
        }

        const double diff = 0.001;
        const double lowerLimit = 7.5;
        const double upperLimit = 220.0;

        readonly double MinimalWert = Double.MinValue;
        readonly double Blaumeise = 0.0121;
        readonly double WenigerAlsWildkatze = lowerLimit - diff;
        readonly double Wildkatze = lowerLimit;
        readonly double MehrAlsWildkatze = lowerLimit + diff;
        readonly double Luchs = 36.0;
        readonly double WenigerAlsBraunbaer = upperLimit - diff;
        readonly double Braunbaer = upperLimit;
        readonly double MehrAlsBraunbaer = upperLimit + diff;
        readonly double Wisent = 500.0;
        readonly double MaximalWert = Double.MaxValue;

        DoubleRangeValidation validation = null;
    }

    class TestDoubleObject : BaseObject
    {
        public double Gewicht { get; set; }
    }

}
