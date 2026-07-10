using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Basics;

namespace RecordsCollectionData
{
    public enum Country
    {
        None,
        USA,
        Kanada,
        GB,
        Deutschland,
        Irland
    }

    public class Interpret : BaseObject
    {
        public static void AddValidations()
        {
            BaseValidations.AddValidation<Interpret>(new EnumValidation<Country>("Country", "Land"));
            BaseValidations.AddValidation<Interpret>(new IntegerRangeValidation("Members", "Musiker", 1, false, 8, false));
        }

        public Interpret(int id, string name, Country country, int members, DateTime founded)
          : base(id, name, ObjectState.Stored)
        {
            Country = country;
            Members = members;
            Founded = founded;
        }

        public Country Country { get; private set; }
        public int Members { get; private set; }
        public DateTime Founded { get; private set; }
    }

    public class Interprets : BaseObjects
    {
        static public Interprets CreateNewInterprets()
        {
            Interprets interprets = new Interprets();
            interprets.AddIntepret(21, "Creedance Clearwater Revieval", Country.USA, 4, DateTime.Now);
            interprets.AddIntepret(22, "Eurythmics", Country.GB, 2, DateTime.Now);
            interprets.AddIntepret(23, "Nina Hagen", Country.Deutschland, 1, DateTime.Now);
            interprets.AddIntepret(24, "Styx", Country.USA, 5, DateTime.Now);
            
            return interprets;
        }

        static public Interpret CreateNewInterpret()
        {
            const int newId = 39;
            return new Interpret(newId, "Creedence Clearwater Revival", Country.USA, 4, DateTime.Now);
        }


        public Interpret GetInterpret(int id)
        {
            return GetObject<Interpret>(id);
        }

        public void FillInterprets()
        {
            AddIntepret(1, "Aerosmith", Country.USA, 5, DateTime.Now);
            AddIntepret(2, "Cars", Country.USA, 5, DateTime.Now);
            AddIntepret(3, "Boston", Country.USA, 5, DateTime.Now);
            AddIntepret(4, "Bob Dylan", Country.USA, 5, DateTime.Now);
            AddIntepret(5, "Foreigner", Country.USA, 6, DateTime.Now);
            AddIntepret(6, "Heart", Country.Kanada, 5, DateTime.Now);
            AddIntepret(7, "Meat Loaf", Country.USA, 4, DateTime.Now);
            AddIntepret(8, "P!nk", Country.USA, 4, DateTime.Now);
            AddIntepret(9, "Tom Petty", Country.USA, 4, DateTime.Now);
            AddIntepret(10, "Rolling Stones", Country.GB, 4, DateTime.Now);
            AddIntepret(11, "Rush", Country.Kanada, 3, DateTime.Now);
            AddIntepret(12, "Scorpions", Country.Deutschland, 5, DateTime.Now);
            AddIntepret(14, "Simple Minds", Country.GB, 4, DateTime.Now);
            AddIntepret(15, "Tina Turner", Country.USA, 5, DateTime.Now);
            AddIntepret(16, "ZZ Top", Country.USA, 3, DateTime.Now);
        }
        private bool AddIntepret(int id, string name, Country country, int members, DateTime founded)
        {
            Interpret interpret = new Interpret(id, name, country, members, founded);
            return this.InsertObject(interpret);
        }


    }

}
