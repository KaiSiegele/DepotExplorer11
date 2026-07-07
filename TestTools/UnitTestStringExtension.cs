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
            Assert.IsFalse("".IsName());
            Assert.IsFalse("J".IsName());
            Assert.IsFalse("j".IsName());
            Assert.IsTrue("Ja".IsName());
            Assert.IsFalse("ja".IsName());
            Assert.IsFalse("Ja kob".IsName());

            CheckValidString(s => s.IsName(), false, false, false, true);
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
            Assert.IsFalse("".IsAbbreviation());
            Assert.IsFalse("U".IsAbbreviation());

            CheckValidString(s => s.IsAbbreviation(), false, true, false, false);
        }

        [TestMethod]
        public void TestIsIdentificationCode()
        {
            Assert.IsFalse("".IsIdentificationCode());
            Assert.IsFalse("U".IsIdentificationCode());
            Assert.IsFalse("2".IsIdentificationCode());
            Assert.IsTrue("U2".IsIdentificationCode());
            Assert.IsTrue("2U".IsIdentificationCode());

            CheckValidString(s => s.IsIdentificationCode(), true, true, true, false);
        }

        [TestMethod]
        public void TestAllDigits()
        {
            Assert.IsFalse("".AreAllDigits());
            Assert.IsTrue("1".AreAllDigits());

            CheckValidString(s => s.AreAllDigits(), true, false, false, false);
        }


        void CheckValidString(Func<string, bool> praed, bool isNumberValid, bool isValidAbbreviation, bool isValidIDCode, bool isValidName)
        {
            Assert.AreEqual(isNumberValid, praed(validNumber));
            Assert.AreEqual(isValidAbbreviation, praed(validAbbreviation));
            Assert.AreEqual(isValidIDCode, praed(validIDCode));
            Assert.AreEqual(isValidName, praed(validName));
        }

        readonly string validNumber = "22926";
        readonly string validAbbreviation = "USA";
        readonly string validIDCode = "A1G1JX";
        readonly string validName = "Rhababer";

    }
}
