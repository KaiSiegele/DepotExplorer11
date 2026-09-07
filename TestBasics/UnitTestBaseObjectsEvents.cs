using Basics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RecordsCollectionData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TestBasics;
using TestObjects;

namespace TestObjects
{
    internal class ObjectsListener
    {
        public void Connect(BaseObjects bos)
        {
            bos.Inserted += OnObjectInserted;
            bos.Updated += OnObjectUpdated;
            bos.Removed += OnObjectRemoved;
            bos.Loading += OnObjectsLoading;
            bos.Loaded += OnObjectsLoaded;
            bos.Cleared += OnObjectsCleared;
        }

        public void Disconnect(BaseObjects bos)
        {
            bos.Inserted -= OnObjectInserted;
            bos.Updated -= OnObjectUpdated;
            bos.Removed -= OnObjectRemoved;
            bos.Loading -= OnObjectsLoading;
            bos.Loaded -= OnObjectsLoaded;
            bos.Cleared -= OnObjectsCleared;
        }

        public int ObjectInserted { get; private set; }
        public int ObjectUpdated { get; private set; }
        public int ObjectRemoved { get; private set; }
        public bool ObjectsCleared { get; private set; }
        public bool ObjectsLoading { get; private set; }
        public bool ObjectsLoaded { get; private set; }

        private void OnObjectInserted(int id, BaseObject baseObject)
        {
            ObjectInserted = id;
        }

        private void OnObjectUpdated(int id, BaseObject baseObject)
        {
            ObjectUpdated = id;
        }

        private void OnObjectRemoved(int id, BaseObject baseObject)
        {
            ObjectRemoved = id;
        }

        private void OnObjectsCleared()
        {
            ObjectsCleared = true;
        }

        private void OnObjectsLoading(BaseObject bo)
        {
            ObjectsLoading = true;
        }

        private void OnObjectsLoaded(BaseObject bo)
        {
            ObjectsLoaded = true;
        }
    }

    /// <summary>
    /// Zusammenfassungsbeschreibung für UnitTestBaseObjectsEvents
    /// </summary>
    [TestClass]
    public class UnitTestBaseObjectsEvents
    {
        public UnitTestBaseObjectsEvents()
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
        //[ClassInitialize()]

        // Verwenden Sie ClassCleanup, um nach Ausführung aller Tests in einer Klasse Code auszuführen.
        // [ClassCleanup()]
        // public static void MyClassCleanup() { }
        //
        // Mit TestInitialize können Sie vor jedem einzelnen Test Code ausführen. 
        [TestInitialize()]
        public void InitData()
        {
            records = new Records();
            records.FillRecords();
            listener = new ObjectsListener();
            listener.Connect(records);
        }

        //
        // Mit TestCleanup können Sie nach jedem einzelnen Test Code ausführen.
        [TestCleanup()]
        public void DisconnectListener() 
        {
            listener.Disconnect(records);
        }

        #endregion

        [TestMethod]
        public void TestBaseObjectInsertedV1()
        {
            // Failed 
            Record candyO = new Record(4, "Candy-o", Genre.Rock, 2, new DateTime(1979, 1, 1), 4.5, false);
            
            bool wrong = records.InsertObject(candyO);
            
            Assert.IsFalse(wrong, "Record bereits vorhanden");
            CheckObjectEvents(0, 0, 0);

            // Successful
            Record permanentVacation = Records.CreateNewRecord();
            
            bool ok = records.InsertObject(permanentVacation);           
            
            Assert.IsTrue(ok, "Record erfolgreich eingefügt");
            CheckObjectEvents(permanentVacation.Id, 0, 0);
        }

        [TestMethod]
        public void TestBaseObjectInsertedV2()
        {
            // Failed 
            Record candyO = new Record(4, "Candy-o", Genre.Rock, 2, new DateTime(1979, 1, 1), 4.5, false);
            
            bool wrong = records.AddObject(candyO);
            
            Assert.IsFalse(wrong, "Record bereits vorhanden");
            CheckObjectEvents(0, 0, 0);

            // Successful but no event 
            Record permanentVacation = Records.CreateNewRecord();
            
            bool ok = records.AddObject(permanentVacation);
            
            Assert.IsTrue(ok, "Record erfolgreich eingefügt");
            CheckObjectEvents(0, 0, 0);
        }

        [TestMethod]
        public void TestBaseObjectUpdated()
        {
            // Failed
            Record permanentVacation = Records.CreateNewRecord();
            
            bool wrong = records.UpdateObject(permanentVacation);
            
            Assert.IsFalse(wrong, "Record nicht vorhanden");
            CheckObjectEvents(0, 0, 0);

            // Successful
            Record desire = new Record(4, "Desire", Genre.Rock, 4, new DateTime(1976, 6, 1), 4.0, false);
            
            bool ok = records.UpdateObject(desire);
            
            Assert.IsTrue(ok, "Record erfolgreich aktualisiert");
            CheckObjectEvents(0, desire.Id, 0);
        }

        [TestMethod]
        public void TestBaseObjectRemoved()
        {
            // Failed
            Record permanentVacation = Records.CreateNewRecord();

            bool wrong = records.RemoveObject(permanentVacation);

            Assert.IsFalse(wrong, "Record nicht vorhanden");
            CheckObjectEvents(0, 0, 0);

            // Successful
            Record desire = new Record(4, "Desire", Genre.Rock, 4, new DateTime(1976, 6, 1), 4.0, false);
            
            bool ok = records.RemoveObject(desire);
            
            Assert.IsTrue(ok, "Record erfolgreich gelöscht");
            CheckObjectEvents(0, 0, desire.Id);
        }

        [TestMethod]
        public void TestBaseObjectsCleared()
        {
            records.ClearObjects();

            CheckObjectsEvents(false, false, true);
            CheckObjectEvents(0, 0, 0);
        }

        [TestMethod]
        public void TestBaseObjectsInserted()
        {
            var newRecords = Records.CreateNewRecords();
            records.InsertObjects(newRecords);

            CheckObjectsEvents(true, true, false);
            CheckObjectEvents(0, 0, 0);
        }

        [TestMethod]
        public void TestBaseObjectsRemoved()
        {
            records.RemoveObjects();

            CheckObjectsEvents(true, true, false);
            CheckObjectEvents(0, 0, 0);
        }

        private void CheckObjectEvents(int expectedInserted, int expectedUpdated, int expectedRemoved)
        {
            Assert.AreEqual(expectedInserted, listener.ObjectInserted);
            Assert.AreEqual(expectedUpdated, listener.ObjectUpdated);
            Assert.AreEqual(expectedRemoved, listener.ObjectRemoved);
        }

        private void CheckObjectsEvents(bool expectedLoading, bool expectedLoaded, bool expectedCleared)
        {
            Assert.AreEqual(expectedLoading, listener.ObjectsLoading);
            Assert.AreEqual(expectedLoaded, listener.ObjectsLoaded);
            Assert.AreEqual(expectedCleared, listener.ObjectsCleared);
        }

        private Records records = null;
        private ObjectsListener listener = null;

    }
}
