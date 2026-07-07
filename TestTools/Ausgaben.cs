using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestTools
{
    class Ausgaben
    {
        public Ausgaben()
        {
            _dtAusgaben.Columns.Add("Datum", typeof(DateTime));
            _dtAusgaben.Columns.Add("Beschreibung", typeof(string));
            _dtAusgaben.Columns.Add("Categorie", typeof(int));
            _dtAusgaben.Columns.Add("Preis", typeof(double));
            _dtAusgaben.Columns.Add("Mwst", typeof(double));
            _dtAusgaben.Columns.Add("Gesamt", typeof(double));
            _dtAusgaben.Columns.Add("Rabatt", typeof(double));
            _dtAusgaben.Columns.Add("Endpreis", typeof(double));

            AddAusgabe(new DateTime(2017, 1, 23), "Aldi", 1, 18.0, 2.0);
            AddAusgabe(new DateTime(2017, 1, 24), "Sky", 1, 20.0);
            AddAusgabe(new DateTime(2017, 1, 25), "Heimann", 2, 30.0, 5.0);
            AddAusgabe(new DateTime(2017, 1, 27), "Fressnapf", 3, 15.5);
            AddAusgabe(new DateTime(2017, 1, 28), "Edeka", 1, 10.0, 1.6);
            AddAusgabe(new DateTime(2017, 1, 30), "Amazon", 2, 10.0);
        }

        private bool AddAusgabe(DateTime datum, string beschreibung, int categorie, double summe, double rabatt = 0.0)
        {
            Debug.Assert(summe > 0.0); ;
            bool result;
            try
            {
                double mwst = CalculateMwst(summe, categorie);
                double gesamt = summe + mwst;
                _dtAusgaben.Rows.Add(datum, beschreibung, categorie, summe, mwst, gesamt, rabatt, gesamt - rabatt);
                result = true;
            }
            catch (Exception ex)
            {
                Debug.Write("AddAusgabe: " + ex.Message);
                result = false;
            }
            return result;
        }

        public DataTable Table
        {
            get
            {
                return _dtAusgaben;
            }
        }

        public DataRow GetAusgabe(string beschreibung)
        {
            return (from frow in _dtAusgaben.AsEnumerable() where frow.Field<string>("Beschreibung") == beschreibung select frow).FirstOrDefault();
        }

        public IEnumerable<string> GetBeschreibungen()
        {
            return (from frow in _dtAusgaben.AsEnumerable() select frow.Field<string>("Beschreibung"));
        }

        public bool HasColumn(string field, Type type, bool isType)
        {
            DataColumn col = GetColumn(field);
            if (col != null)
            {
                if (isType)
                    return col.DataType == type;
                else
                    return col.DataType != type;
            }
            else
                return false;
        }

        public bool HasColumn(string field)
        {
            DataColumn col = GetColumn(field);
            if (col != null)
                return true;
            else
                return false;
        }

        DataColumn GetColumn(string field)
        {
            return (from fcol in _dtAusgaben.Columns.Cast<DataColumn>() where fcol.ColumnName == field select fcol).FirstOrDefault();
        }

        static public double CalculateMwst(double summe, int categorie)
        {
            double mwstSatz;
            switch (categorie)
            {
                case 2: // Buecher
                case 3: // Katzenfutter 
                    mwstSatz = 7.0;
                    break;
                default:
                    mwstSatz = 19.0;
                    break;
            }
            return summe * mwstSatz / 100.0;
        }

        private DataTable _dtAusgaben = new DataTable();
    }
}
