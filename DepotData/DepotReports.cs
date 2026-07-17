using Basics;
using Persistence;
using System;
using System.Data;
using System.Linq;
using Tools;

namespace DepotData
{
    /// <summary>
    /// Report, der die Entwicklung eines Depots über die Jahre ermittelt
    /// </summary>
    public class DepotEntwicklungReport : BaseReport
    {
        public DepotEntwicklungReport()
        {
            DepotId = BaseObject.NotSpecified;

            AddColumn("Jahr", "System.Int32");
            AddColumn("Kaeufe", "System.Double");
            AddColumn("Verkaeufe", "System.Double");
            AddColumn("Dividende", "System.Double");
            AddColumn("Gesamtwert", "System.Double");
            AddColumn("Gewinn", "System.Double");
        }

        public int DepotId { set; get; }

        public override bool FillTable()
        {
            string title = Resources.LoadDepotEntwicklungData;

            bool result = false;
            DataTable dtVerkaeufeKaeufe = new DataTable();
            string query = string.Format("select j.Id as Jahr, sum(bs.Kauf) as Kaeufe, sum(bs.Verkauf) as Verkaeufe, sum(bs.Dividende) as Dividende from Jahre j " +
                                          "inner join Bestaende bs on bs.Jahr <= J.Id " +
                                          "where bs.Depot = {0}  " +
                                          "group by j.Id", DepotId);

            if (LoadTable(title, query, dtVerkaeufeKaeufe))
            {
                DataTable dtBestande = new DataTable();
                query = string.Format("select b.Depot as Depot, b.Jahr as Jahr, sum(b.Anteile * IIF(ISNULL(k.Wert), 0.0, k.Wert)) as Gesamtwert from Bestaende b " +
                        "left outer join Kurse k on b.Wertpapier = k.Wertpapier and b.Jahr = k.Jahr " + 
                        "where b.Depot = {0} group by Depot, b.Jahr", DepotId);

                if (LoadTable(title, query, dtBestande))
                {
                    try
                    {
                        var dtResult = (from t1 in dtVerkaeufeKaeufe.AsEnumerable()
                                        join t2 in dtBestande.AsEnumerable() on t1.Field<int>("Jahr") equals t2.Field<int>("Jahr")
                                        select new
                                        {
                                            Jahr = t1.Field<int>("Jahr"),
                                            Verkaeufe = t1.Field<double>("Verkaeufe"),
                                            Kaeufe = t1.Field<double>("Kaeufe"),
                                            Dividende = t1.Field<double>("Dividende"),
                                            Gesamtwert = t2.Field<double>("Gesamtwert")
                                        }).ToList();

                        foreach (var rowResult in dtResult)
                        {
                            DataRow newRow = _dataTable.NewRow();
                            newRow.SetIntValue("Jahr", rowResult.Jahr);
                            newRow.SetDoubleValue("Gesamtwert", rowResult.Gesamtwert);
                            newRow.SetDoubleValue("Kaeufe", rowResult.Kaeufe);
                            newRow.SetDoubleValue("Verkaeufe", rowResult.Verkaeufe);
                            newRow.SetDoubleValue("Dividende", rowResult.Dividende);
                            newRow.SetDoubleValue("Gewinn", rowResult.Gesamtwert - rowResult.Kaeufe + rowResult.Verkaeufe + rowResult.Dividende);
                            _dataTable.Rows.Add(newRow);
                        }

                        result = true;

                    }
                    catch (Exception ex)
                    {
                        Log.Write("DepotReports", "LoadEntwicklungReport", ex);

                    }
                }
            }
            return result;
        }
    }

    /// <summary>
    /// Report für den Jahresabschluss eines Depots. Die Werte am Ende
    /// des Jahres werden mit denen des Vorjahres verglichen.
    /// </summary>
    public class DepotJahresAbschlussgReport : BaseReport
    {
        public DepotJahresAbschlussgReport()
        {
            DepotId = BaseObject.NotSpecified;
            JahrId = BaseObject.NotSpecified;

            AddColumn("Wertpapier", "System.String");
            AddColumn("Vorjahr", "System.Double");
            AddColumn("Verkauf", "System.Double");
            AddColumn("Kauf", "System.Double");
            AddColumn("Dividende", "System.Double");
            AddColumn("Anteile", "System.Double");
            AddColumn("Kurswert", "System.Double");
            AddColumn("Gesamtwert", "System.Double");
            AddColumn("Gewinn", "System.Double");
        }

        public int DepotId { set; get; }
        public int JahrId { set; get; }

        public override bool FillTable()
        {
            bool result = false;
            string query =
              string.Format(
                "select Name, b.Kauf as Kauf, b.Verkauf as Verkauf, b.Dividende as Dividende, b.Verkauf + b.Dividende - b.Kauf as Saldo, b.Anteile as Anteile, IIF(ISNULL(k.Wert), 0.0, k.Wert) as Kurswert, b.Anteile * IIF(ISNULL(k.Wert), 0.0, k.Wert) as Gesamtwert, IIF(ISNULL(bv.Anteile), 0.0, bv.Anteile) * IIF(ISNULL(kv.Wert), 0.0, kv.Wert) as Vorjahr " +
                "from (((Bestaende b inner join Wertpapiere w on w.Id = b.Wertpapier) " +
                "left outer join Kurse k on k.Wertpapier = b.Wertpapier and k.Jahr = b.Jahr) " +
                "left outer join Bestaende bv on bv.Depot = b.Depot and bv.Wertpapier = b.Wertpapier and bv.Jahr = b.Jahr - 1) " +
                "left outer join Kurse kv on kv.Wertpapier = b.Wertpapier and kv.Jahr = b.Jahr - 1 " +
                "where b.Depot = {0} and b.Jahr = {1}",
                DepotId,
                JahrId);

            if (LoadTable(Resources.LoadDepotJahresAbschlussData, query, _dataTable))
            {
                var gewinnCalculator = new GewinnCalculator();
                _dataTable.UpdateRows(gewinnCalculator);
                result = true;
            }
            return result;
        }

        class GewinnCalculator : DataRowUpdater
        {
            public override void Update(DataRow row)
            {
                double gesamtWert = row.GetDoubleValue("Gesamtwert");
                double vorjahr = row.GetDoubleValue("Vorjahr");
                double saldo = row.GetDoubleValue("Saldo");
                double gewinn = gesamtWert - vorjahr + saldo;
                row.SetDoubleValue("Gewinn", gewinn);
            }
        }
    }

    /// <summary>
    /// Report, der die Entwicklung eines Wertpapiers in einem Depot über die Jahre ermittelt
    /// </summary>
    public class DepotWertpapierEntwicklungReport : BaseReport
    {
        public DepotWertpapierEntwicklungReport()
        {
            WertpapierId = BaseObject.NotSpecified;
            DepotId = BaseObject.NotSpecified;

            AddColumn("Jahr", "System.Int32");
            AddColumn("Kaeufe", "System.Double");
            AddColumn("Verkaeufe", "System.Double");
            AddColumn("Dividende", "System.Double");
            AddColumn("Anteile", "System.Double");
            AddColumn("Kurswert", "System.Double");
            AddColumn("Gesamtwert", "System.Double");
            AddColumn("Gewinn", "System.Double");
        }

        public int DepotId { set; get; }
        public int WertpapierId { set; get; }

        public override bool FillTable()
        {
            bool result = false;

            string query =
                  string.Format(
                    "select b.Jahr as Jahr, b.Anteile as Anteile, IIF(ISNULL(k.Wert), 0.0, k.Wert) as Kurswert, b.Anteile * IIF(ISNULL(k.Wert), 0.0, k.Wert) as Gesamtwert, sum(bs.Kauf) as Kaeufe, sum(bs.Verkauf) as Verkaeufe, sum(bs.Dividende) as Dividende " +
                    "from (Bestaende b inner join Bestaende bs on bs.Depot = b.Depot and bs.Wertpapier = b.Wertpapier and bs.Jahr <= b.Jahr) " +
                    "left outer join Kurse k on k.Jahr = b.Jahr and k.Wertpapier = b.Wertpapier " +
                    "where b.Depot = {0} and b.Wertpapier = {1} " +
                    "group by b.Jahr, b.Anteile, IIF(ISNULL(k.Wert), 0.0, k.Wert), b.Anteile * IIF(ISNULL(k.Wert), 0.0, k.Wert) " +
                    "order by b.Jahr",
                    DepotId,
                    WertpapierId);

            if (LoadTable(Resources.LoadDepotWertpapierEntwicklungData, query, _dataTable))
            {
                var gewinnCalculator = new GewinnCalculator();
                _dataTable.UpdateRows(gewinnCalculator);
                result = true;
            }
            return result;
        }

        class GewinnCalculator : DataRowUpdater
        {
            public override void Update(DataRow row)
            {
                double gesamtWert = row.GetDoubleValue("Gesamtwert");
                double kaeufe = row.GetDoubleValue("Kaeufe");
                double verkaeufe = row.GetDoubleValue("Verkaeufe");
                double dividende = row.GetDoubleValue("Dividende");
                double gewinn = gesamtWert - kaeufe + verkaeufe + dividende;
                row.SetDoubleValue("Gewinn", gewinn);
            }
        }
    }
}

 
