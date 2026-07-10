using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Basics;

namespace RecordsCollectionData
{
    public enum Genre
    {
        None,
        Schlager,
        Pop,
        Rock,
        HardRock,
    }

    public class Record : BaseObject
    {
        public static void AddValidations()
        {
            BaseValidations.AddValidation<Record>(new StringValidation("Name", "Name", 4, 16));
            BaseValidations.AddValidation<Record>(new EnumValidation<Genre>("Genre", "Genre"));
            BaseValidations.AddValidation<Record>(new LinkValidation("Interpret", "Interpret"));
            BaseValidations.AddValidation<Record>(new DoubleRangeValidation("Stars", "Sterne", 1.0, true, 5.0, true));
        }


        public Record(int id, string name, Genre genre, int interpret, DateTime releaseDate, double stars, bool collection)
          : base(id, name, ObjectState.Stored)
        {
            this.Genre = genre;
            this.Interpret = interpret;
            this.ReleaseDate = releaseDate;
            this.Stars = stars;
            this.Collection = collection;
        }

        public Genre Genre { get; private set; }
        public int Interpret { get; private set; }
        public DateTime ReleaseDate { get; private set; }
        public Double Stars { get; private set; }
        public bool Collection { get; private set; }
    }

    public class Records : BaseObjects
    {
        static public Records CreateNewRecords()
        {
            Records records = new Records();

            records.AddRecord(21, "Permanent Vacation", Genre.HardRock, 1, new DateTime(1987, 8, 1), 4.0, false);
            records.AddRecord(22, "Candy-O", Genre.Rock, 2, new DateTime(1979, 6, 1), 4.0, true);
            records.AddRecord(23, "Third Stage", Genre.Rock, 3, new DateTime(1986, 10, 1), 4.0, false);
            records.AddRecord(24, "Blood On The Tracks", Genre.Rock, 4, new DateTime(1975, 2, 1), 4.0, false);
            records.AddRecord(25, "Agent Provocateur", Genre.Rock, 5, new DateTime(1984, 12, 1), 4.0, false);

            return records;
        }

        static public Record CreateNewRecord()
        {
            const int newId = 39;
            return new Record(newId, "Permanent Vacation", Genre.HardRock, 1, new DateTime(1987, 8, 1), 4.0, false);
        }

        public Record GetRecord(int id)
        {
            return GetObject<Record>(id);
        }

        public void FillRecords()
        {
            AddRecord(1, "Pump", Genre.HardRock, 1, new DateTime(1989, 10, 1), 4.0, false);
            AddRecord(2, "Best Of", Genre.Rock, 2, new DateTime(1985, 7, 1), 4.5, true);
            AddRecord(3, "Boston", Genre.Rock, 3, new DateTime(1976, 12, 1), 4.5, false);
            AddRecord(4, "Desire", Genre.Rock, 4, new DateTime(1976, 7, 1), 4.5, false);
            AddRecord(5, "Four", Genre.Rock, 5, new DateTime(1981, 11, 1), 4.5, false);
            AddRecord(6, "Heart", Genre.Rock, 6, new DateTime(1985, 9, 1), 4.5, false);
            AddRecord(7, "Bad Out Of Hell", Genre.HardRock, 7, new DateTime(1977, 12, 1), 4.5, false);
            AddRecord(8, "Try this", Genre.Pop, 8, new DateTime(2003, 1, 1), 3.0, false);
            AddRecord(9, "Full moon fever", Genre.Rock, 9, new DateTime(1989, 3, 1), 4.5, false);
            AddRecord(10, "Tattoo you", Genre.Rock, 10, new DateTime(1981, 8, 1), 4.0, false);
        }

        private bool AddRecord(int id, string name, Genre genre, int interpret, DateTime releaseDate, double stars, bool collection)
        {
            Record record = new Record(id, name, genre, interpret, releaseDate, stars, collection);
            return this.AddObject(record);
        }
    }
}
