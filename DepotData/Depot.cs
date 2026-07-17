using Basics;
using DepotData.Validations;
using System.Collections.Generic;
using Tools;

namespace DepotData
{
    public class Depot : BaseObject
    {
        internal static void AddValidations()
        {
            BaseValidations.AddValidation<Depot>(new UniqueNameValidation("Name", Resources.Depot, 4, 12, CachedData.Depots));
            BaseValidations.AddValidation<Depot>(new LinkValidation("Bank", Resources.Bank));
            BaseValidations.AddValidation<Depot>(new KontoNummerValidation());
        }

        public Depot()
        {
            Bank = NotSpecified;
            KontoNummer = string.Empty;
        }

        public static Depot CreateDepot()
        {
            Depot depot = BaseObject.CreateDefault<Depot>(ObjectState.Inserted);
            depot.Id = MetaData.GetNextObjectId(MetaData.ObjektTypID.Depot);
            return depot;
        }

        public override string ToString()
        {
            return Resources.Depot + " " + Name;
        }

        public int Bank { get; set; }
        public string KontoNummer { get; set; }
    }

    public class Depots : BaseObjects
    {
        public override string ToString()
        {
            return Misc.GetNumberDescription(Count, Resources.Depot, Resources.Depots);
        }

        public IEnumerable<Depot> GetDepotsUsingBank(int bankId)
        {
            return GetObjects<Depot>(d => d.Bank == bankId);
        }

        public Depot? GetDepotByKontoNummer(string kontoNummer)
        {
            return GetSingleObject<Depot>(d => d.KontoNummer == kontoNummer);
        }

    }
}
