using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Basics;
using TestBasics;
using RecordsCollectionData;

namespace TestObjects
{

    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestBaseObjects
    /// </summary>
    [TestClass]
    public class UnitTestBaseObjects
    {
        public UnitTestBaseObjects()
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
 
        // Mit TestInitialize können Sie vor jedem einzelnen Test Code ausführen. 
        [TestInitialize()]
        public void RefreshData()
        {   
            interprets = new Interprets();
            interprets.FillInterprets();
        }

        //
        // Mit TestCleanup können Sie nach jedem einzelnen Test Code ausführen.
        // [TestCleanup()]
        // public void MyTestCleanup() { }
        //
        #endregion

 
        [TestMethod]
        public void TestGetObject()
        {
            Interpret rollingStones = interprets.GetObject<Interpret>(10);
            Interpret noInterpret = interprets.GetObject<Interpret>(13);
            Record noRecord = interprets.GetObject<Record>(13);

            Assert.IsNotNull(rollingStones, "Interpret gefunden");
            Assert.AreEqual("Rolling Stones", rollingStones.Name, "Richtiger Interpret gefunden");
            Assert.IsNull(noInterpret, "Kein Intepret mit der Id vorhanden");
            Assert.IsNull(noRecord, "In der Liste stehen nur Records");
        }

        [TestMethod]
        public void TestGetFirstObject()
        {
            Interpret foreigner = interprets.GetFirstObject<Interpret>(i => i.Members > 5);
            Interpret noInterpret = interprets.GetFirstObject<Interpret>(i => i.Country == Country.Irland);
            Record noRecord = interprets.GetFirstObject<Record>(i => i.Name == "Heart");

            Assert.IsNotNull(foreigner, "Interpret gefunden");
            Assert.AreEqual("Foreigner", foreigner.Name, "Richtiger Interpret gefunden");
            Assert.IsNull(noInterpret, "Kein Intepret aus Deutschland vorhanden");
            Assert.IsNull(noRecord, "In der Liste stehen nur Interpreten");
        }

        [TestMethod]
        public void TestHasObject()
        {
            bool ok = interprets.HasObject<Interpret>(i => i.Country == Country.Kanada && i.Members == 3);
            bool wrong1 = interprets.HasObject<Interpret>(i => i.Members == 2);
            bool wrong2 = interprets.HasObject<Record>(i => i.Id == 4);

            Assert.IsTrue(ok, "Interpret gefunden");
            Assert.IsFalse(wrong1, "Kein Intepret mit der 2 Mitgliedern vorhanden");
            Assert.IsFalse(wrong2, "In der Liste stehen nur Interpreten");
        }

        [TestMethod]
        public void TestCountObjects()
        {
            int canadianInterpets = interprets.CountObjects<Interpret>(i => i.Country == Country.Kanada);
            int irishInterprets = interprets.CountObjects<Interpret>(i => i.Country == Country.Irland);
            int usInterprets = interprets.CountObjects<Interpret>(i => i.Country == Country.USA);

            Assert.AreEqual(2, canadianInterpets, "Anzahl Kanadischer Interpreten richtig");
            Assert.AreEqual(0, irishInterprets, "Anzahl Irischer Interpreten richtig");
            Assert.AreEqual(10, usInterprets, "Anzahl Interpreten aus den USA richtig");
        }

   
        [TestMethod]
        public void TestGetObjectsV1()
        {
            int[] ids = new int[] { 6, 14, 8, 9, 6, 1, 16 };

            List<Interpret> foundInterprets = interprets.GetObjects<Interpret>(ids).ToList();

            Assert.AreEqual(7, foundInterprets.Count(), "7 Interpreten gefunden");
            Assert.AreEqual(2, foundInterprets.Count(p => p.Name == "Heart"), "Interpret 2 mal gefunden");
            Assert.IsTrue(foundInterprets.Any(r => r.Name == "P!nk"), "Record in der Liste");
            Assert.IsTrue(foundInterprets.Any(r => r.Name == "Tom Petty"), "Record in der Liste");
            Assert.IsTrue(foundInterprets.Any(r => r.Name == "Aerosmith"), "Record in der Liste");
        }

        [TestMethod]
        public void TestGetObjectsV2()
        {
            List<Interpret> foundInterprets = interprets.GetObjects<Interpret>(i => i.Country == Country.Kanada).ToList();

            Assert.AreEqual(2, foundInterprets.Count(), "2 Interpreten gefunden");
            Assert.IsTrue(foundInterprets.Any(p => p.Name == "Heart"), "Heart in der Liste");
            Assert.IsTrue(foundInterprets.Any(r => r.Name == "Rush"), "Record in der Liste");
        }

        [TestMethod]
        public void TestGetAllObjects()
        {
            List<Record> foundRecords = interprets.GetAllObjects<Record>().ToList();

            Assert.IsEmpty(foundRecords);

            List<Interpret> foundInterprets = interprets.GetAllObjects<Interpret>().ToList();
            Assert.AreEqual(interprets.Count(), foundInterprets.Count());
        }

        [TestMethod]
        public void TestInsertObject()
        {
            // Failed
            Interpret eurythmiscs = new Interpret(5, "Eurythmisc", Country.GB, 3, DateTime.Now);

            bool wrong = interprets.InsertObject(eurythmiscs);
            Interpret foreigner = interprets.GetInterpret(5);

            Assert.IsFalse(wrong, "Interpret bereits vorhanden");
            Assert.IsNotNull(foreigner, "Interpret noch gefunden");
            Assert.AreEqual("Foreigner", foreigner.Name, "Interpret nicht überschrieben");

            // Successful
            Interpret CCR = Interprets.CreateNewInterpret();
            int newId = CCR.Id;

            bool ok = interprets.InsertObject(CCR);
            Interpret interpret = interprets.GetInterpret(newId);

            Assert.IsTrue(ok, "Interpret erfolgreich eingefügt");
            Assert.IsNotNull(interpret, "Neuen Interpret auch gefunden");
            Assert.AreEqual("Creedence Clearwater Revival", interpret.Name, "Neuer Interpret korrekt eingefügt");
        }

        [TestMethod]
        public void TestAddObject()
        {
            // Failed
            Interpret eurythmiscs = new Interpret(5, "Eurythmisc", Country.GB, 3, DateTime.Now);
            
            bool wrong = interprets.AddObject(eurythmiscs);
            Interpret foreigner = interprets.GetInterpret(5);

            Assert.IsFalse(wrong, "Interpret bereits vorhanden");
            Assert.IsNotNull(foreigner, "Interpret noch gefunden");
            Assert.AreEqual("Foreigner", foreigner.Name, "Interpret nicht überschrieben");
            
            // Successful
            Interpret CCR = Interprets.CreateNewInterpret();
            int newId = CCR.Id;

            bool ok = interprets.AddObject(CCR);
            Interpret interpret = interprets.GetInterpret(newId);
            
            Assert.IsTrue(ok, "Interpret erfolgreich eingefügt");
            Assert.IsNotNull(interpret, "Neuen Interpret auch gefunden");
            Assert.AreEqual("Creedence Clearwater Revival", interpret.Name, "Neuer Interpret korrekt eingefügt");
        }

        public void TestUpdateObject()
        {
            // Failed
            Interpret CCR = Interprets.CreateNewInterpret();
            int newId = CCR.Id;
            
            bool wrong = interprets.UpdateObject(CCR);
            Interpret interpret = interprets.GetInterpret(newId);

            Assert.IsFalse(wrong, "Interpret nicht vorhanden");
            Assert.IsNull(interpret, "Neuen Interpret auch nicht gefunden");

            // Successful
            DateTime founded = new DateTime(1976, 1, 1);
            int members = 5;
            Interpret foreigner = new Interpret(5, "Foreigner", Country.USA, members, founded);
            
            bool ok = interprets.InsertObject(foreigner);
            Interpret foreignerUpdated = interprets.GetInterpret(5);

            Assert.IsTrue(ok, "Interpret erfolgreich aktualisiert");       
            Assert.IsNotNull(foreignerUpdated, "Updated Interpret noch gefunden");
            Assert.AreEqual("Foreigner", foreignerUpdated.Name, "Interpret nicht überschrieben");
            Assert.AreEqual(members, foreignerUpdated.Members, "Members updated");
            Assert.AreEqual(founded, foreignerUpdated.Founded, "Founded updated");
        }

        public void TestRemoveObject()
        {
            // Failed
            Interpret CCR = Interprets.CreateNewInterpret();
            int newId = CCR.Id;

            bool wrong = interprets.RemoveObject(CCR);
            Assert.IsFalse(wrong, "Interpret nicht vorhanden");
            Interpret interpret = interprets.GetInterpret(newId);
            Assert.IsNull(interpret, "Neuen Interpret auch nicht gefunden");

            // Successful
            Interpret foreigner = new Interpret(5, "Foreigner", Country.USA, 5, new DateTime(1976, 1, 1));
            bool ok = interprets.RemoveObject(foreigner);

            Assert.IsTrue(ok, "Interpret erfolgreich relöscht");
            Interpret interpretRemoved = interprets.GetInterpret(5);
            Assert.IsNull(interpretRemoved, "Gelöschten Interpret nicht mehr gefunden");
        }

        [TestMethod]
        public void TestSetObjectAsRemoved()
        {
            bool wrong = interprets.SetObjectAsRemoved(25);
            Assert.IsFalse(wrong, "Nicht vorhandener Interpret kann nicht SetRemoved gesetzt werden");

            const int newId = 39;
            Interpret bobSeger = new Interpret(newId, "Bob Seger", Country.USA, 4, DateTime.Now)
            {
                ObjectState = ObjectState.Inserted
            };

            bool ok1 = interprets.InsertObject(bobSeger);
            bool ok2 = interprets.SetObjectAsRemoved(newId);
            bool ok3 = interprets.SetObjectAsRemoved(5);
            

            Assert.IsTrue(ok1, "Interpret erfolgreich eingefügt");
            Assert.IsTrue(ok2, "Neuen Interpret erfolgreich SetRemoved gesetzt");
            Assert.IsTrue(ok3, "Vorhandenen Interpret erfolgreich SetRemoved gesetzt");

            Assert.IsNull(interprets.GetInterpret(newId), "Neu eingefügter Interpret wurde gelöscht");
            Assert.IsTrue(CheckInterpretState(5, ObjectState.Removed));
            Assert.IsTrue(CheckInterpretState(6, ObjectState.Stored));
        }

        [TestMethod]
        public void TestSetObjectsAsStored()
        {
            const int newId = 39;
            Interpret bobSeger = new Interpret(newId, "Bob Seger", Country.USA, 4, DateTime.Now)
            {
                ObjectState = ObjectState.Inserted
            };

            bool ok1 = interprets.InsertObject(bobSeger);
            bool ok2 = interprets.SetObjectAsRemoved(4);
            Interpret rush = interprets.GetInterpret(11);
            rush.ObjectState = ObjectState.Updated;

            Assert.IsTrue(ok1, "Interpret erfolgreich eingefügt");
            Assert.IsTrue(ok2, "Interpret erfolgreich SetRemoved gesetzt");

            Assert.IsTrue(CheckInterpretState(4, ObjectState.Removed));
            Assert.IsTrue(CheckInterpretState(7, ObjectState.Stored));
            Assert.IsTrue(CheckInterpretState(11, ObjectState.Updated));
            Assert.IsTrue(CheckInterpretState(newId, ObjectState.Inserted));
            
            interprets.SetObjectsAsStored();

            Assert.IsNull(interprets.GetInterpret(4), "Gelöschter Interpret nicht mehr vorhanden");
            Assert.IsTrue(CheckInterpretState(7, ObjectState.Stored));
            Assert.IsTrue(CheckInterpretState(11, ObjectState.Stored));
            Assert.IsTrue(CheckInterpretState(newId, ObjectState.Stored));
        }

        [TestMethod]
        public void TestInsertObjects()
        {
            Interprets sourceInterprets = Interprets.CreateNewInterprets();
            Interprets targetInterprets = Interprets.CreateNewInterprets();

            bool wrong = targetInterprets.InsertObjects(sourceInterprets);
            bool ok = interprets.InsertObjects(sourceInterprets);

            Assert.IsFalse(wrong, "Interpreten wurden nicht eingefügt");
            Assert.IsTrue(ok, "Interpreten wurden erfolgreich eingefügt");

            CheckAllIds("Interprets", interprets, new List<int> { 1, 15, 21, 24 });
        }

        [TestMethod]
        public void TestClearObjects()
        {
            Assert.IsGreaterThan(0, interprets.Count());

            interprets.ClearObjects();
            Assert.AreEqual(0, interprets.Count());
        }

        [TestMethod]
        public void TestRemoveAllObjects()
        {
            const int newId = 39;
            Interpret bobSeger = new Interpret(newId, "Bob Seger", Country.USA, 4, DateTime.Now)
            {
                ObjectState = ObjectState.Inserted
            };

            bool ok1 = interprets.InsertObject(bobSeger);
            bool ok2 = interprets.SetObjectAsRemoved(4);
            Interpret rush = interprets.GetInterpret(11);
            rush.ObjectState = ObjectState.Updated;

            Assert.IsTrue(ok1, "Interpret erfolgreich eingefügt");
            Assert.IsTrue(ok2, "Interpret erfolgreich SetRemoved gesetzt");

            interprets.RemoveObjects();

            Assert.IsTrue(CheckInterpretState(4, ObjectState.Removed));
            Assert.IsTrue(CheckInterpretState(5, ObjectState.Removed));
            Assert.IsTrue(CheckInterpretState(11, ObjectState.Removed));
            Assert.IsNull(interprets.GetInterpret(newId), "Gelöschter Interpret nicht mehr vorhanden");
        }

        private void CheckAllIds(string desc, BaseObjects bos, IEnumerable<int> ids)
        {
            foreach(int id in ids)
            {
                BaseObject bo = bos.GetObject<BaseObject>(id);
                Assert.IsNotNull(bo, string.Format("Id {0} in {1} vorhanden", ids, desc));
            }
        }

        private bool CheckInterpretState(int id, ObjectState state)
        {
            Interpret interpret = interprets.GetInterpret(id);
            if (interpret != null)
            {
                return interpret.ObjectState == state;
            }
            else
            {
                return false;
            }
        }

        private Interprets interprets = null;
    }
}
