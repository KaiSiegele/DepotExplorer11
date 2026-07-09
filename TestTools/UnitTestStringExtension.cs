using System;
using Tools;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestTools
{
    [TestClass]
    public class UnitTestStringExtension
    {

        [TestMethod]
        public void TestIsName()
        {
            Assert.IsFalse("".IsName(), "Too short");
            Assert.IsFalse("J".IsName(), "Too short");
            Assert.IsFalse("j".IsName(), "Too short");
            Assert.IsTrue("Ja".IsName());

            Assert.IsTrue("Jakop".IsName());
            Assert.IsFalse("Ja kob".IsName(), "Space after first letter");
            Assert.IsFalse("JaKob".IsName(), "Capital letter after first letter");
            Assert.IsFalse("jakop".IsName(), "Starting with small letter");
        }

        [TestMethod]
        public void TestIsIsLocationName()
        {
            Assert.IsTrue("Ahrensburg".IsLocationName());
            Assert.IsFalse("ahrensburg".IsLocationName());

            Assert.IsTrue("Bad Oldesloe".IsLocationName());
            Assert.IsFalse("bad Oldesloe".IsLocationName());
            Assert.IsFalse("Bad oldesloe".IsLocationName());

            Assert.IsTrue("Neustadt in Holstein".IsLocationName());
            Assert.IsFalse("Neustadt In Holstein".IsLocationName());
            Assert.IsFalse("Neustadt in holstein".IsLocationName());

            Assert.IsTrue("Wanne-Eickel".IsLocationName());
            Assert.IsFalse("Wanne-eickel".IsLocationName());
            Assert.IsFalse("wanne-Eickel".IsLocationName());
        }

        [TestMethod]
        public void TestIsAbbreviation()
        {
            Assert.IsFalse("".IsAbbreviation(), "Too short");
            Assert.IsFalse("U".IsAbbreviation(), "Too short");
            Assert.IsTrue("UK".IsAbbreviation());

            Assert.IsTrue("USA".IsAbbreviation());
            Assert.IsFalse("U A".IsAbbreviation(), "Containing spaces");
            Assert.IsFalse("USa".IsAbbreviation(), "Containing small letters");
            Assert.IsFalse("US2".IsAbbreviation(), "Containing digits");
        }

        [TestMethod]
        public void TestIsIdentificationCode()
        {
            Assert.IsFalse("".IsIdentificationCode(),  "Too short");
            Assert.IsFalse("U".IsIdentificationCode(), "Too short");
            Assert.IsFalse("2".IsIdentificationCode(), "Too short");
            Assert.IsTrue("U2".IsIdentificationCode());

            Assert.IsTrue("2U2".IsIdentificationCode());
            Assert.IsFalse("2u2".IsIdentificationCode(), "Containing small letters");
            Assert.IsFalse("2 2".IsIdentificationCode(), "Containing spaces");
        }

        [TestMethod]
        public void TestAllDigits()
        {
            Assert.IsFalse("".AreAllDigits(), "No digits");
            Assert.IsTrue("1".AreAllDigits());

            Assert.IsTrue("22926".AreAllDigits());
            Assert.IsFalse("22C26".AreAllDigits(), "Containing letters");
            Assert.IsFalse("22 22".AreAllDigits(), "Containing spaces");
        }

        [TestMethod]
        public void TestIsKontoNummer()
        {
            Assert.IsFalse("".IsKontoNummer(), "Too short");
            Assert.IsFalse("DE123456789".IsKontoNummer(), "Too short");
            Assert.IsTrue("DE1234567890".IsKontoNummer());
    
            Assert.IsTrue("DE12345678901234".IsKontoNummer());
            Assert.IsFalse("De12345678901234".IsKontoNummer(), "First two chars containing small letters");
            Assert.IsFalse("D 12345678901234".IsKontoNummer(), "First two chars containing spaces");
            Assert.IsFalse("D012345678901234".IsKontoNummer(), "First two chars containing digits");
            Assert.IsFalse("DE12345678D01234".IsKontoNummer(), "Last chars containing capitals");
            Assert.IsFalse("DE12d45678901234".IsKontoNummer(), "Last chars containing small letters");
            Assert.IsFalse("DE123456 8901234".IsKontoNummer(), "Last chars containing spaces");
        }
    }
}
